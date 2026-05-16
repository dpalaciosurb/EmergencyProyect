using Logica.Library;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Logica
{
    public class LEstudiantes : Librarys
    {
        private List<TextBox> listTextBox;
        private List<Label> listLabel;
        private PictureBox image;

        public LEstudiantes(List<TextBox> listTextBox, List<Label> listLabel, object[] objetos)
        {
            this.listTextBox = listTextBox;
            this.listLabel = listLabel;
            image = (PictureBox)objetos[0];
        }

        public void Registrar()
        {
            if (listTextBox[0].Text.Equals(""))
            {
                listLabel[0].Text = "ID!";
                listLabel[0].ForeColor = Color.Red;
                listTextBox[0].Focus();
            }

            if (listTextBox[1].Text.Equals(""))
            {
                listLabel[1].Text = "Nombre!";
                listLabel[1].ForeColor = Color.Red;
                listTextBox[1].Focus();
            }

            if (listTextBox[2].Text.Equals(""))
            {
                listLabel[2].Text = "Apellido!";
                listLabel[2].ForeColor = Color.Red;
                listTextBox[2].Focus();
            }

            if (listTextBox[3].Text.Equals(""))
            {
                listLabel[3].Text = "Email!";
                listLabel[3].ForeColor = Color.Red;
                listTextBox[3].Focus();
            }

            //validacion para comprobar el formato de los datos ingresados

            if(textboxevent.comprobarFormatoId(listTextBox[0].Text))
            {

            }
            else
            {
                listLabel[0].Text = "ID no valido!";
                listLabel[0].ForeColor = Color.Red;
                listTextBox[0].Focus();
            }
            if (textboxevent.comprobarFormatoCadena(listTextBox[1].Text))
            {

            }
            else
            {
                listLabel[1].Text = "Nombre no valido!";
                listLabel[1].ForeColor = Color.Red;
                listTextBox[1].Focus();
            }

            if (textboxevent.comprobarFormatoCadena(listTextBox[2].Text))
            {

            }
            else
            {
                listLabel[2].Text = "Apellido no valido!";
                listLabel[2].ForeColor = Color.Red;
                listTextBox[2].Focus();
            }

            if (textboxevent.comprobarFormatoEmail(listTextBox[3].Text))
            {
                var imageArray = uploadimage.ImageToByte(image.Image);
            }
            else
            {
                listLabel[3].Text = "Email no valido!";
                listLabel[3].ForeColor = Color.Red;
                listTextBox[3].Focus();
            }

            
        }
    }
}
