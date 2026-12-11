using Business;
using Business.Data;
using Business.Data.Laboratorio;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
namespace WebLab
{
    public partial class CondicionUso : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                CargarListas();
            }

        }

        
        private void CargarListas()
        {
            string  m_strSQL = @"  Select TOP 1 * FROM LAB_CondicionUso order by idCondicionUso desc "; ///10.12.2026 Pantalla de inicio para aceptar terminos y condiciones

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
            }
        }

        
        protected void btn_aceptarTerminosCondiciones_Click(object sender, EventArgs e)
        {
            if (Session["usuarioPendienteAceptacion"] == null)
            {
                Response.Redirect("Logout.aspx", true);
                return;
            }

            int i_idusuario = int.Parse(Session["usuarioPendienteAceptacion"].ToString());
            Usuario oUser = new Usuario();
            oUser = (Usuario)oUser.Get(typeof(Usuario), i_idusuario);

            if (oUser != null)
            {
                Session["usuarioPendienteAceptacion"] = null;

                //Actualizar la fecha en la bd
                oUser.FechaAceptaTerminosCondiciones = DateTime.Now;
                oUser.Save();
                //Actualizo acceso en log
                LogAccesoTerminosCondiciones RegistroAcceso = new LogAccesoTerminosCondiciones();
                RegistroAcceso.IdUsuario = oUser.IdUsuario;
                RegistroAcceso.IdCondicionUso = int.Parse(ucCondicionUso.IdCondicion);
                RegistroAcceso.Fecha = DateTime.Now;
                RegistroAcceso.Save();

                Session["usuarioContinuar"] = oUser.IdUsuario;
                Response.Redirect("~/Login.aspx", false);
            }
            else
            {
                Response.Redirect("Logout.aspx", true);
            }
        }
    }
}