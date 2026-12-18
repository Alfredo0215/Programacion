//------------------------------------------------------------
//Clase del formulario de la mesa de prácticas 3.
//Programación Orientada a Objetos 26B.
//Ingeniería en Computación.
//Centro Universitario de la Costa.
//FSA. 03/12/2026.
//------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PO26B_FSA.Mesas_De_Practicas
{
    public partial class MesaDePracticas3 : Form
    {
        //---------------------------------------------------------------------
        // Constructor. Al abrir la mesa no se muestra ninguna práctica.
        //---------------------------------------------------------------------
        public MesaDePracticas3()
        {
            InitializeComponent();
            PnlPracticas1.Visible = false;
            PnlPracticas2.Visible = false;
            PnlPracticas3.Visible = false;
            PnlPracticas4.Visible = false;
        }

        //---------------------------------------------------------------------
        // Alterna el panel elegido y oculta los otros tres. "mostrar" se
        // calcula antes de ocultar todo para que un segundo clic lo cierre.
        //---------------------------------------------------------------------
        private void AlternarPractica(Panel elegido)
        {
            bool mostrar = !elegido.Visible;
            PnlPracticas1.Visible = false;
            PnlPracticas2.Visible = false;
            PnlPracticas3.Visible = false;
            PnlPracticas4.Visible = false;
            elegido.Visible = mostrar;
        }

        //---------------------------------------------------------------------
        // Muestra u oculta el panel de la práctica 1.
        //---------------------------------------------------------------------
        private void BtnPractica1_Click(object sender, EventArgs e)
        {
            AlternarPractica(PnlPracticas1);
        }

        //---------------------------------------------------------------------
        // Muestra u oculta el panel de la práctica 2.
        //---------------------------------------------------------------------
        private void BtnPractica2_Click(object sender, EventArgs e)
        {
            AlternarPractica(PnlPracticas2);
        }

        //---------------------------------------------------------------------
        // Muestra u oculta el panel de la práctica 3.
        //---------------------------------------------------------------------
        private void BtnPractica3_Click(object sender, EventArgs e)
        {
            AlternarPractica(PnlPracticas3);
        }

        //---------------------------------------------------------------------
        // Muestra u oculta el panel de la práctica 4.
        //---------------------------------------------------------------------
        private void BtnPractica4_Click(object sender, EventArgs e)
        {
            AlternarPractica(PnlPracticas4);
        }
    }
}
