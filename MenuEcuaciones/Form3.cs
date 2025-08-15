using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MenuEcuaciones
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        private void Form3_Load(object sender, EventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {
            ///////////////////////////////////////////////////////////////////
            ////////////////////                              /////////////////
            ///////////////////     VERIFICACION DE DATOS    //////////////////
            //////////////////                              ///////////////////
            ///////////////////////////////////////////////////////////////////

            //verifica si no todo los valores son 0
            if (a1.Text == "0" && a2.Text == "0" && a3.Text == "0" &&
                 b1.Text == "0" && b2.Text == "0" && b3.Text == "0" &&
                 c1.Text == "0" && c2.Text == "0" && c3.Text == "0" &&
                 d1.Text == "0" && d2.Text == "0" && d3.Text == "0")
            {
                MessageBox.Show("El sistema es inconsistente, vuelve a ingresar los valores");
            }
            //verifica si todos los operadores fueron seleccionados
            if (operador1.SelectedIndex == -1 || operador2.SelectedIndex == -1 || operador3.SelectedIndex == -1 || operador4.SelectedIndex == -1 || operador5.SelectedIndex == -1 || operador6.SelectedIndex == -1 || operador7.SelectedIndex == -1 || operador8.SelectedIndex == -1 || operador9.SelectedIndex == -1 || operador10.SelectedIndex == -1 || operador11.SelectedIndex == -1 || operador12.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un operador + o -");
            }

            //verifica si todos los campos tiene solo numeros
            double valor;
            if (!double.TryParse(a1.Text, out valor) ||
                !double.TryParse(a2.Text, out valor) ||
                !double.TryParse(a3.Text, out valor) ||
                !double.TryParse(b1.Text, out valor) ||
                !double.TryParse(b2.Text, out valor) ||
                !double.TryParse(b3.Text, out valor) ||
                !double.TryParse(c1.Text, out valor) ||
                !double.TryParse(c2.Text, out valor) ||
                !double.TryParse(c3.Text, out valor) ||
                !double.TryParse(d1.Text, out valor) ||
                !double.TryParse(d2.Text, out valor) ||
                !double.TryParse(d3.Text, out valor))
            {
                MessageBox.Show("Ingrese solo números en todos los campos");
            }

            ///////////////////////////////////////////////////////////////////
            ////////////////////                              /////////////////
            ///////////////////  INICIA EL PROCESO DE DELTA  //////////////////
            //////////////////                              ///////////////////
            ///////////////////////////////////////////////////////////////////

            // Paso 1: Convertir y aplicar el signo según los operadores
            double A1 = double.Parse(a1.Text) * (operador1.Text == "-" ? -1 : 1);
            double A2 = double.Parse(a2.Text) * (operador2.Text == "-" ? -1 : 1);    //////////////////////////////////////
            double A3 = double.Parse(b1.Text) * (operador3.Text == "-" ? -1 : 1);    ///VARIABLES GENERALES, NO TOCAR!!!///
            double B1 = double.Parse(b2.Text) * (operador4.Text == "-" ? -1 : 1);    //////////////////////////////////////
            double B2 = double.Parse(c1.Text) * (operador5.Text == "-" ? -1 : 1);
            double B3 = double.Parse(c2.Text) * (operador6.Text == "-" ? -1 : 1);
            double C1 = double.Parse(c2.Text) * (operador7.Text == "-" ? -1 : 1);
            double C2 = double.Parse(c2.Text) * (operador8.Text == "-" ? -1 : 1);
            double C3 = double.Parse(c2.Text) * (operador9.Text == "-" ? -1 : 1);
            double D1 = double.Parse(c2.Text) * (operador10.Text == "-" ? -1 : 1);
            double D2 = double.Parse(c2.Text) * (operador11.Text == "-" ? -1 : 1);
            double D3 = double.Parse(c2.Text) * (operador12.Text == "-" ? -1 : 1);

            // Paso 2: Multiplicaciones
            double dd1 = A1 * ((B2 * C3) - (B3 * C2));
            double dd2 = B1 * ((A2 * C3) - (A3 * C2));
            double dd3 = C1 * ((A2 * B3) - (B3 * B2));

            // Guardamos el signo original de dd2
            bool dd2Negativo = dd2 < 0;

            // Invertimos el signo de dd2
            double dd2Invertido = -dd2;

            // Paso 3: Delta con dd2 invertido
            double delta = dd1 + dd2Invertido + dd3;


            // Mostrar resultados
            lbldd1.Text = dd1.ToString("0.00");
            lbldd2.Text = dd2.ToString("0.00");
            lbldd3.Text = dd3.ToString("0.00");
            lbldelta.Text = delta.ToString("0.00");

            // Verificamos que el resultado no es 0
            double deltaValue;
            if (double.TryParse(lbldelta.Text, out deltaValue) && deltaValue == 0)
            {
                MessageBox.Show("El sistema tiene múltiples resultados, ingrese valores de nuevo");
            }

            ///////////////////////////////////////////////////////////////////
            ////////////////////                              /////////////////
            ///////////////////    INICIA EL PROCESO DE x̄1   //////////////////
            //////////////////                              ///////////////////
            ///////////////////////////////////////////////////////////////////


            // Multiplicaciones
            double mult1 = D1 * ((B2 * C3) - (B3 * C2));
            double mult2 = B1 * ((D2 * C3) - (D3 * C2));
            double mult3 = C1 * ((D2 * B3) - (D3 * B2));
            double rdx1;

            // Guardamos el signo original de mult2
            bool mult2Negativo = mult2 < 0;

            // Invertimos el signo de mult2
            double mult2Invertido = -mult2;

            // Decidir suma o resta según el signo original de mult2
            double dx1 = mult1 + mult2Invertido + mult3;

            // Mostrar en el label con formato
            lbldx1.Text = dx1.ToString("0.00");

            //Sacamos el resultado de x̄1
            rdx1 = dx1 / delta;

            //Imprimimos el resulado final de x̄1
            lblrdx1.Text = rdx1.ToString("0.00");


            ///////////////////////////////////////////////////////////////////
            ////////////////////                              /////////////////
            ///////////////////    INICIA EL PROCESO DE x̄2   //////////////////
            //////////////////                              ///////////////////
            ///////////////////////////////////////////////////////////////////

            // Multiplicaciones
            double multx12 = A1 * ((D2 * C3) - (D3 * C2));
            double multx22 = D1 * ((A2 * C3) - (A3 * C2));
            double multx32 = C1 * ((A2 * D3) - (A3 * D2));
            double rdx2;


            // Invertimos el signo de mult2
            double multx22Invertido = -multx22;

            // Decidir suma o resta según el signo original de mult2
            double dx2 = multx12 + multx22Invertido + multx32;

            // Mostrar en el label con formato
            lbldx2.Text = dx2.ToString("0.00");

            //Sacamos el resultado de x̄2
            rdx2 = dx2 / delta;

            //Imprimimos el resulado final de x̄2
            lblrdx2.Text = rdx2.ToString("0.00");

            ///////////////////////////////////////////////////////////////////
            ////////////////////                              /////////////////
            ///////////////////    INICIA EL PROCESO DE x̄3   //////////////////
            //////////////////                              ///////////////////
            ///////////////////////////////////////////////////////////////////

            // Multiplicaciones
            double multx121 = A1 * ((B2 * D3) - (B3 * D2));
            double multx223 = B1 * ((A2 * D3) - (A3 * D2));
            double multx323 = D1 * ((A2 * B3) - (A3 * B2));
            double rdx3;


            // Invertimos el signo de mult2
            double multx223Invertido = -multx223;

            // Decidir suma o resta según el signo original de mult2
            double dx3 = multx121 + multx223Invertido + multx323;

            // Mostrar en el label con formato
            lbldx3.Text = dx3.ToString("0.00");

            //Sacamos el resultado de x̄2
            rdx3 = dx3 / delta;

            //Imprimimos el resulado final de x̄2
            lblrdx3.Text = rdx3.ToString("0.00");
        }

        private void btnregresar_Click_1(object sender, EventArgs e)
        {
            Form1 ventana = new Form1();
            ventana.Show();
            this.Hide();
        }

        private void borrar2_Click_1(object sender, EventArgs e)
        {
            ///////////////////////////////////////////////////////////////////
            ////////////////////                              /////////////////
            /////////////////// INICIA EL PROCESO DE BORRADO //////////////////
            //////////////////                              ///////////////////
            ///////////////////////////////////////////////////////////////////

            a1.Text = "";
            a2.Text = "";
            a3.Text = "";
            b1.Text = "";
            b2.Text = "";
            b3.Text = "";
            c1.Text = "";
            c2.Text = "";
            c3.Text = "";
            d1.Text = "";
            d2.Text = "";
            d3.Text = "";

            lbldd1.Text = "";
            lbldd2.Text = "";
            lbldelta.Text = "";
            lbldx1.Text = "";
            lbldx2.Text = "";
            lblrdx1.Text = "";
            lblrdx2.Text = "";
            lbldd3.Text = "";
            lbldd3.Text = "";
        }
    }
}

