using Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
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
                    CargarGrilla();
                }
            }
            else
                Response.Redirect(Page.ResolveUrl("~/FinSesion.aspx"), false);
        }

       
       
        private void CargarGrilla()
        {
            /// 10.12.2026 Pantalla para ver el listado de todas las aceptaciones del usuario
            string m_strSQL = " Select idLogAcceso, fecha, version , idCondicionUso from vta_LAB_HistoricoCondicionUso where idUsuario = " + int.Parse(Session["idUsuario"].ToString()) + " order by fecha desc ";

            SqlConnection conn = (SqlConnection)NHibernateHttpModule.CurrentSession.Connection; 
            DataSet Ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(m_strSQL, conn);
            adapter.Fill(Ds);

            gvLista.DataSource = Ds.Tables[0];
            gvLista.DataBind();

        }

        protected void gvLista_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvLista.PageIndex = e.NewPageIndex;
            int currentPage = gvLista.PageIndex + 1;
            CurrentPageLabel.Text = "Página " + currentPage.ToString() + " de " + gvLista.PageCount.ToString();
            CargarGrilla();
        }

       

        protected void gvLista_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lbl = (LinkButton) e.Row.Cells[1].Controls[1];
                lbl.ForeColor = Color.Green;
                lbl.ToolTip = "Haga clic aquí para ver más datos.";
                lbl.Attributes.Add("onclick", "CondicionUsoVersion("+lbl.CommandArgument + ", '" + lbl.Text + "'); return false;");
                lbl.Style.Add("cursor", "pointer");

                e.Row.Cells[1].Controls.Add(lbl);
            }
        }

    }
}