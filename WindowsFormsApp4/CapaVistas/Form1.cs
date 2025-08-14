using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp4.BLL;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
      
        private Grafo grafo;
        private List<string> rutaActual = new List<string>();

        public Form1()
        {
            InitializeComponent();
            grafo = new Grafo();
            ConfigurarControles();

            // Suscribe el evento Paint de tu PictureBox.
           
            this.pictureBoxMapa.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBoxMapa_Paint);
        }

        private void ConfigurarControles()
        {
            foreach (var nodo in grafo.GetNodos())
            {
                comboBoxO.Items.Add(nodo);
                comboBoxD.Items.Add(nodo);
            }
            // Inicializa los ComboBox para que un elemento esté seleccionado por defecto
            if (comboBoxO.Items.Count > 0)
            {
                comboBoxO.SelectedIndex = 0;
            }
            if (comboBoxD.Items.Count > 0)
            {
                comboBoxD.SelectedIndex = 1;
            }
        }

      
      

        // Nuevo método para pintar la ruta en el PictureBox
        private void pictureBoxMapa_Paint(object sender, PaintEventArgs e)
        {
            // Solo dibuja si hay una ruta para pintar
            if (rutaActual.Count > 1)
            {
                Pen pen = new Pen(Color.LightSkyBlue, 7); // Crea un lápiz verde de 5 píxeles de grosor

                // Itera sobre los nodos de la ruta y dibuja una línea entre cada par
                for (int i = 0; i < rutaActual.Count - 1; i++)
                {
                    string nodoOrigen = rutaActual[i];
                    string nodoDestino = rutaActual[i + 1];

                    if (grafo.mapaUbicaciones.ContainsKey(nodoOrigen) && grafo.mapaUbicaciones.ContainsKey(nodoDestino))
                    {
                        Point p1 = grafo.mapaUbicaciones[nodoOrigen];
                        Point p2 = grafo.mapaUbicaciones[nodoDestino];
                        e.Graphics.DrawLine(pen, p1, p2);
                    }
                }
                pen.Dispose(); // Libera los recursos del lápiz
            }
        }

       

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBoxO.SelectedItem == null || comboBoxD.SelectedItem == null)
            {
                MessageBox.Show("Por favor, seleccione un origen y un destino.");
                return;
            }

            richTextBox1.Clear();
            richTextBox2.Clear();
            richTextBox3.Clear();
            rutaActual.Clear();

            string origenStr = comboBoxO.SelectedItem.ToString();
            string destinoStr = comboBoxD.SelectedItem.ToString();
            char origenChar = origenStr[0];
            char destinoChar = destinoStr[0];

            // Obtén la ruta y el texto del método Dijkstra.
            (string dijkstraResult, List<string> ruta) = grafo.Dijkstra(origenChar, destinoChar);
            rutaActual = ruta;
            richTextBox1.AppendText(dijkstraResult + Environment.NewLine);


            Grafo miGrafo = new Grafo();
            string resultadoFloyd = miGrafo.Floyd();
            richTextBox2.Text = resultadoFloyd + Environment.NewLine;

            string resultadoWarshall = miGrafo.Warshall();
            richTextBox3.Text = resultadoWarshall;
            



            pictureBoxMapa.Refresh();

        }

        private void pictureBoxMapa_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void richTextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
