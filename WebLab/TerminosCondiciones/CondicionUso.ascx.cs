using Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebLab
{
    public partial class CondicionUsoControl : System.Web.UI.UserControl
    {
        public string Texto
        {
            get { return litCondicionesUso.Text; }
            set { litCondicionesUso.Text = value; }
        }

        public string Version
        {
            get { return lblVersion.Text; }
            set { lblVersion.Text = value; }
        }

        public string FechaAceptacion
        {
            get { return lblFechaAceptacion.Text; }
            set { lblFechaAceptacion.Text = value; }
        }

        public string IdCondicion
        {
            get { return HFIdCondicion.Value; }
            set { HFIdCondicion.Value = value; }
        }

        public bool MostrarDatosAceptacion
        {
            get { return pnlMiAceptacion.Visible; }
            set { pnlMiAceptacion.Visible = value; }
        }

        public string Titulo
        {
            get
            {
                return lblTitulo.Text;
            }
            set
            {
                lblTitulo.Text = value;
            }
        }
    }
}