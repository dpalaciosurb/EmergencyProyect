using Logica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsEjemplo
{
    public partial class Form1 : Form
    {
        private LEstudiantes estudiante;
        public Form1()
        {
            InitializeComponent();

            var listTextBox = new List<TextBox>();
            listTextBox.Add(txtId);
            listTextBox.Add(txtNombre);
            listTextBox.Add(txtApellido);
            listTextBox.Add(txtEmail);

            var listLabel = new List<Label>();

            listLabel.Add(lblId);
            listLabel.Add(lblName);
            listLabel.Add(lblApellido);
            listLabel.Add(lblEmail);

            Object[] objetos = { pbImgEstudiante, listLabel};

            estudiante = new LEstudiantes(listTextBox, listLabel, objetos);
        }

        private void pbImgEstudiante_Click(object sender, EventArgs e)
        {
            estudiante.uploadimage.CargarImagen(pbImgEstudiante);
        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {
            if (txtId.Text.Equals(""))
            {
                lblId.ForeColor = Color.LightSlateGray;
            }
            else
            {
                lblId.ForeColor = Color.Green;
                lblId.Text = "ID";
            }
        }

        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            estudiante.textboxevent.numberKeyPress(e);
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            if (txtNombre.Text.Equals(""))
            {
                lblName.ForeColor = Color.LightSlateGray;
            }
            else
            {
                lblName.ForeColor = Color.Green;
                lblName.Text = "Nombre";
            }
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            estudiante.textboxevent.textKeyPress(e);
        }

        private void txtApellido_TextChanged(object sender, EventArgs e)
        {
            if (txtApellido.Text.Equals(""))
            {
                lblApellido.ForeColor = Color.LightSlateGray;
            }
            else
            {
                lblApellido.ForeColor = Color.Green;
                lblApellido.Text = "Apellido";
            }
        }

        private void txtApellido_KeyPress(object sender, KeyPressEventArgs e)
        {
            estudiante.textboxevent.textKeyPress(e);
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            if (txtEmail.Text.Equals(""))
            {
                lblEmail.ForeColor = Color.LightSlateGray;
            }
            else
            {
                lblEmail.ForeColor = Color.Green;
                lblEmail.Text = "Email";
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            estudiante.Registrar();
            
        }
    }
}
