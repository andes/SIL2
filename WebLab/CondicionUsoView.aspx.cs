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
    public partial class CondicionUsoVersion : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["idUsuario"] != null)
            {
                if (!Page.IsPostBack)
                {
                    CargarListas();
                }
            }else Response.Redirect(Page.ResolveUrl("~/FinSesion.aspx"), false);

        }

        private void CargarListas()
        {
            if(Request["IdCondicionUso"] != null)
            {
                DataSet Ds = new DataSet();
                string m_strSQL = @"  Select texto, version FROM LAB_CondicionUso where idCondicionUso= @IdCondicionUso";

                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SIL_ReadOnly"].ConnectionString); ///Performance: conexion de solo lectura           
                
                using (SqlCommand cmd = new SqlCommand(m_strSQL, conn))
                {
                    cmd.Parameters.AddWithValue("@IdCondicionUso", int.Parse(Request["IdCondicionUso"]));
                    conn.Open();
                 
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(Ds);
                }

                if (Ds.Tables[0].Rows.Count > 0)
                {
                    litCondicionesUso.Text = Ds.Tables[0].Rows[0]["texto"].ToString();
                    lblVersion.Text = Ds.Tables[0].Rows[0]["version"].ToString().Replace(",", ".");
                }
            }
            

        }
    }
}