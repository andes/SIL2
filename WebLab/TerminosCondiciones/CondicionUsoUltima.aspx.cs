using Business;
using Business.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebLab.TerminosCondiciones
{
    public partial class MisAceptaciones : System.Web.UI.Page
    {
        public Usuario oUser = new Usuario();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["idUsuario"] != null)
            {
                oUser = (Usuario)oUser.Get(typeof(Usuario), int.Parse(Session["idUsuario"].ToString()));
             
                if (!Page.IsPostBack)
                    CargarListas();
            }
            else
                Response.Redirect("../FinSesion.aspx", false);
           

        }


        private void CargarListas()
        {
            string m_strSQL  = @" select top 1 texto, version, l.idCondicionUso, fecha
                                    from LAB_LogAccesoTerminosCondiciones l
                                    inner join LAB_CondicionUso cod on cod.idCondicionUso = l.idCondicionUso
                                    where idUsuario = " + oUser.IdUsuario + " order by fecha desc ";
          
            /// 10.12.2026 pantalla para ver la ultima aceptacion del usuario conectado

            SqlConnection conn = (SqlConnection)NHibernateHttpModule.CurrentSession.Connection; ///Performance: conexion de solo lectura
            DataSet Ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(m_strSQL, conn);
            adapter.Fill(Ds);

            conn.Close();
            conn.Dispose();

            if (Ds.Tables[0].Rows.Count > 0)
            {
                DataRow fila = Ds.Tables[0].Rows[0];
                ucCondicionUso.Texto = fila["texto"].ToString();
                ucCondicionUso.IdCondicion = fila["idCondicionUso"].ToString();
                ucCondicionUso.Version = fila["version"].ToString().Replace(',', '.');
                ucCondicionUso.FechaAceptacion = fila["fecha"].ToString();
                ucCondicionUso.MostrarDatosAceptacion = true;
                ucCondicionUso.Titulo = "ULTIMA ACEPTACION";
            }
        }
    }
}