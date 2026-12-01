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
    public partial class CondicionUsoList : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["idUsuario"] != null)
            {
                if (!Page.IsPostBack)
                {
                    CargarListas();
                }
                else
                    Response.Redirect(Page.ResolveUrl("~/FinSesion.aspx"), false);

            }
        }

       
        private void CargarListas()
        {
            string m_strSQL = " Select fecha, version  from vta_LAB_HistoricoCondicionUso where idUsuario = " + int.Parse(Session["idUsuario"].ToString()) + " order by fecha desc ";

            SqlConnection conn = (SqlConnection)NHibernateHttpModule.CurrentSession.Connection; 
            DataSet Ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(m_strSQL, conn);
            adapter.Fill(Ds);

            conn.Close();
            conn.Dispose();

            gvLista.DataSource = Ds.Tables[0];
            gvLista.DataBind();


        }
    }
}