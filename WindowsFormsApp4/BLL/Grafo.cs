using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp4.BLL
{

   public class Grafo
   {
            private int[,] matriz;
            private int nodos;

            private Dictionary<char, int> mapaIndices = new Dictionary<char, int> {
            {'M', 0}, {'I', 1}, {'P', 2}, {'H', 3}, {'L', 4}, {'D', 5}, {'T', 6}, {'C', 7}, {'S', 8}, {'.', 9}, {'-', 10}, {'A', 11}, {'U', 12}, {'B', 13}, {'*', 14}
        };
            private Dictionary<int, string> mapaNombres = new Dictionary<int, string> {
            {0, "MUNICIPALIDAD"}, {1, "IGLESIA"}, {2, "PARQUE"}, {3, "HOSPITAL"}, {4, "LIBRERIA"}, {5, "DULCERIA"}, {6, "TIENDA"}, {7, "CINE"}, {8, "SUPER"}, {9, ".SALON"}, {10, "-DENTISTA"}, {11, "AEROPUERTO"}, {12, "UNIVERSIDAD"}, {13, "BUS"}, {14, "*PANADERIA"}
        };

            
            public Dictionary<string, Point> mapaUbicaciones = new Dictionary<string, Point> {
            
              {"MUNICIPALIDAD", new Point(58, 183)},
              {"IGLESIA", new Point(139, 142)},
              {"PARQUE", new Point(251, 183)},
              {"HOSPITAL", new Point(297, 114)},
              {"LIBRERIA", new Point(409, 117)},
              {"DULCERIA", new Point(371, 180)},
              {"TIENDA", new Point(377, 228)},
              {"CINE", new Point(416, 320)},
              {"SUPER", new Point(397, 388)},
              {".SALON", new Point(302, 384)},
              {"-DENTISTA", new Point(239, 380)},
              {"AEROPUERTO", new Point(132, 382)},
              {"UNIVERSIDAD", new Point(177, 298)},
              {"BUS", new Point(96, 270)},
              {"*PANADERIA", new Point(153, 208)}
        };

            public Grafo()
            {
                nodos = 15;
                matriz = new int[15, 15] {
                { 0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  4,  3 },
                { 0,  0,  9,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  3 },
                { 0,  6,  0,  5,  7,  0,  2,  0,  0,  1,  0,  0,  8,  4,  3 },
                { 0,  0,  9,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
                { 0,  0,  9,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0 },
                { 0,  0,  0,  0,  0,  0,  2,  0,  0,  0,  0,  0,  0,  0,  0 },
                { 0,  0,  9,  0,  0,  4,  0,  0,  7,  1,  0,  0,  0,  0,  0 },
                { 0,  0,  0,  0,  0,  0,  0,  0,  7,  0,  0,  0,  0,  0,  0 },
                { 0,  0,  0,  0,  0,  0,  2,  6,  0,  1,  0,  0,  0,  0,  0 },
                { 0,  0,  9,  0,  0,  0,  2,  0,  7,  0,  2,  0,  0,  0,  0 },
                { 0,  0,  0,  0,  0,  0,  0,  0,  0,  1,  0,  7,  0,  0,  0 },
                { 0,  0,  9,  0,  0,  0,  0,  0,  0,  0,  2,  0,  8,  0,  0 },
                { 0,  0,  9,  0,  0,  0,  0,  0,  0,  0,  0,  7,  0,  4,  0 },
                { 7,  0,  9,  0,  0,  0,  0,  0,  0,  0,  0,  0,  8,  0,  3 },
                { 7,  6,  9,  0,  0,  0,  0,  0,  0,  0,  0,  0,  0,  4,  0 }
            };
            }

            public List<string> GetNodos()
            {
                return new List<string>(mapaNombres.Values);
            }

            public (string resultadoTexto, List<string> rutaNodos) Dijkstra(char inicio, char fin)
            {
                StringBuilder sb = new StringBuilder();
                int origen = mapaIndices[inicio];
                int destino = mapaIndices[fin];

                int[] dist = new int[nodos];
                bool[] visitado = new bool[nodos];
                int[] previo = new int[nodos];

                for (int i = 0; i < nodos; i++)
                {
                    dist[i] = int.MaxValue;
                    visitado[i] = false;
                    previo[i] = -1;
                }

                dist[origen] = 0;

                for (int count = 0; count < nodos - 1; count++)
                {
                    int u = MinDistancia(dist, visitado);
                    if (u == -1) break;
                    visitado[u] = true;

                    for (int v = 0; v < nodos; v++)
                    {
                        if (!visitado[v] && matriz[u, v] > 0 &&
                            dist[u] != int.MaxValue &&
                            dist[u] + matriz[u, v] < dist[v])
                        {
                            dist[v] = dist[u] + matriz[u, v];
                            previo[v] = u;
                        }
                    }
                }

                sb.AppendLine($"[Dijkstra] Ruta más corta de {mapaNombres[origen]} a {mapaNombres[destino]}: {dist[destino]}");
                var rutaNodos = ObtenerRuta(previo, destino);
                sb.Append("Ruta: " + string.Join(" -> ", rutaNodos));
                sb.AppendLine();

                return (sb.ToString(), rutaNodos);
            }

            private int MinDistancia(int[] dist, bool[] visitado)
            {
                int min = int.MaxValue, min_index = -1;
                for (int v = 0; v < nodos; v++)
                {
                    if (!visitado[v] && dist[v] <= min)
                    {
                        min = dist[v];
                        min_index = v;
                    }
                }
                return min_index;
            }

           
            public List<string> ObtenerRuta(int[] previo, int destino)
            {
                List<string> ruta = new List<string>();
                if (previo[destino] == -1)
                {
                    return ruta;
                }

                Stack<int> pilaRuta = new Stack<int>();
                int actual = destino;
                while (actual != -1)
                {
                    pilaRuta.Push(actual);
                    actual = previo[actual];
                }

                while (pilaRuta.Count > 0)
                {
                    ruta.Add(mapaNombres[pilaRuta.Pop()]);
                }
                return ruta;
            }

          
            public string Floyd() 
            {
            // Matriz para almacenar las distancias más cortas
            int[,] dist = new int[nodos, nodos];
            // Matriz para reconstruir los caminos
            int[,] next = new int[nodos, nodos];

           
            for (int i = 0; i < nodos; i++)
            {
                for (int j = 0; j < nodos; j++)
                {
                    // Si no hay arista y no es el mismo nodo, la distancia es "infinita"
                    if (matriz[i, j] == 0 && i != j)
                    {
                        dist[i, j] = int.MaxValue;
                    }
                    else
                    {
                        dist[i, j] = matriz[i, j];
                    }

                    // Inicializar la matriz de caminos
                    if (matriz[i, j] != 0)
                    {
                        next[i, j] = j;
                    }
                    else
                    {
                        next[i, j] = -1;
                    }
                }
            }

           
            for (int k = 0; k < nodos; k++)
            {
                for (int i = 0; i < nodos; i++)
                {
                    for (int j = 0; j < nodos; j++)
                    {
                        // Evitar desbordamiento de enteros
                        if (dist[i, k] != int.MaxValue && dist[k, j] != int.MaxValue)
                        {
                            // Si el camino a través del nodo k es más corto, actualizar la distancia
                            if (dist[i, k] + dist[k, j] < dist[i, j])
                            {
                                dist[i, j] = dist[i, k] + dist[k, j];
                                // Actualizar el camino para incluir k
                                next[i, j] = next[i, k];
                            }
                        }
                    }
                }
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("[Floyd] Rutas más cortas entre todos los pares de nodos:");

            // Construir la cadena de resultados
            for (int i = 0; i < nodos; i++)
            {
                for (int j = 0; j < nodos; j++)
                {
                    if (i != j && dist[i, j] != int.MaxValue)
                    {
                        sb.Append($"  Ruta de {mapaNombres[i]} a {mapaNombres[j]} (distancia: {dist[i, j]}): ");
                        sb.AppendLine(MostrarRutaFloyd(next, i, j));
                    }
                }
            }
            return sb.ToString();
            }

       
        private string MostrarRutaFloyd(int[,] next, int u, int v)
        {
            if (next[u, v] == -1)
            {
                return "No hay ruta.";
            }

            StringBuilder sb = new StringBuilder();
            sb.Append(mapaNombres[u]);
            while (u != v)
            {
                u = next[u, v];
                sb.Append($" -> {mapaNombres[u]}");
            }
            return sb.ToString();
        }
 



           
        public string Warshall()
        {
            // Matriz booleana para el cierre transitivo. True si hay un camino, False si no.
            bool[,] alcance = new bool[nodos, nodos];

            // Inicializar la matriz con la conectividad directa
            for (int i = 0; i < nodos; i++)
            {
                for (int j = 0; j < nodos; j++)
                {
                    
                    alcance[i, j] = (matriz[i, j] > 0 || i == j);
                }
            }

            // El corazón del algoritmo de Warshall
            for (int k = 0; k < nodos; k++)
            {
                for (int i = 0; i < nodos; i++)
                {
                    for (int j = 0; j < nodos; j++)
                    {
                        // Si hay un camino de i a k Y de k a j,
                        // entonces también hay un camino de i a j.
                        alcance[i, j] = alcance[i, j] || (alcance[i, k] && alcance[k, j]);
                    }
                }
            }

           
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("[Warshall] Matriz de conectividad");
            sb.Append("  ");
            for (int j = 0; j < nodos; j++)
            {
                sb.Append($" {j.ToString().PadLeft(2)}");
            }
            sb.AppendLine();
            for (int i = 0; i < nodos; i++)
            {
                sb.Append($"{i.ToString().PadLeft(2)} ");
                for (int j = 0; j < nodos; j++)
                {
                    sb.Append(alcance[i, j] ? " 1" : " 0");
                    sb.Append(" ");
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }
    }
    
}

