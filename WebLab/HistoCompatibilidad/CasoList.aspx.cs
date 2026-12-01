using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;
using Business.Data.Laboratorio;
using Business;
using System.Drawing;
using System.IO;
using CrystalDecisions.Shared;
using CrystalDecisions.ReportSource;
using CrystalDecisions.CrystalReports.Engine;
using Business.Data;
using CrystalDecisions.Web;
//using System.Web.UI.WebControls;

namespace WebLab.HistoCompatibilidad
{
    public partial class CasoList : System.Web.UI.Page
    {
        public CrystalReportSource oCr = new CrystalReportSource();
        public Configuracion oC = new Configuracion();
        public Usuario oUser = new Usuario();

        protected void Page_PreInit(object sender, EventArgs e)
        {
            oCr.Report.FileName = "";
            oCr.CacheDuration = 0;
            oCr.EnableCaching = false;
            HttpContext Context;
                Context = HttpContext.Current;

            if (Session["idUsuario"] != null)
            {
                oUser = (Usuario)oUser.Get(typeof(Usuario), int.Parse(Session["idUsuario"].ToString()));
                oC = (Configuracion)oC.Get(typeof(Configuracion), "IdEfector", oUser.IdEfector);
            }
            else Response.Redirect("../FinSesion.aspx", false);

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {                                   
                    if (Session["idUsuario"] != null)
                    {
                        if (Request["Nombre"] != null) txtNombre.Text = Request["Nombre"].ToString();
                        if (Request["Orden"] != null) ddlTipo.SelectedValue = Request["Orden"].ToString();

                        txtFechaDesde.Value = DateTime.Now.AddDays(-60).ToShortDateString();
                        txtFechaHasta.Value = DateTime.Now.AddDays(1).ToShortDateString();
                           
                     ///       lbltitulo.Text = "CASOS HISTOCOMPATIBILIDAD";
                           
                                
                    VerificaPermisos("Casos Histocompatibilidad");

                    CargarGrillaMedula();

                    btnNuevo.Visible = (Permiso == 2);
 
                }
                    else Response.Redirect("../FinSesion.aspx", false);
               

            }
        }
        protected void Page_Unload(object sender, EventArgs e)
        {
            if (this.oCr.ReportDocument != null)
            {
                this.oCr.ReportDocument.Close();
                this.oCr.ReportDocument.Dispose();
            }
        }
        private string getEstado(int v)
        {
            string m_strSQL = @"select count(*) as cantidad, 'Terminado' as estado from LAB_CasoFiliacion where idTipoCaso = 0 and idEfector=" + oUser.IdEfector.IdEfector.ToString();
           
            switch (v)
                    { case 0:   m_strSQL += " and baja=0 and idUsuarioValida=0 and idUsuarioCarga=0"; break;
                    case 1: m_strSQL += " and baja=0 and idUsuarioValida=0 and idUsuarioCarga>0"; break;
                    case 2: m_strSQL += " and baja=0 and idUsuarioValida>0"; break;
                }
           



            DataSet Ds = new DataSet();
            SqlConnection conn = (SqlConnection)NHibernateHttpModule.CurrentSession.Connection;

            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(m_strSQL, conn);
            adapter.Fill(Ds);

            if (Ds.Tables[0].Rows.Count > 0)

                return Ds.Tables[0].Rows[0][0].ToString();
            else
                return "0";
        }

        private void CargarGrillaMedula()
        {
            if (idServicio.Value=="3")            gvLista.HeaderStyle.BackColor = Color.Gray;

            gvLista.DataSource = LeerDatos("Extendido");
            gvLista.DataBind();
            PonerContadores();
        }

        private void PonerContadores()
        {
            lblNoProcesado.Text = getEstado(0);
            lblEnProceso.Text = getEstado(1);
            lblTerminado.Text = getEstado(2);
        }

        private int Permiso /*el permiso */
        {
            get { return ViewState["Permiso"] == null ? 0 : int.Parse(ViewState["Permiso"].ToString()); }
            set { ViewState["Permiso"] = value; }
        }

        private void VerificaPermisos(string sObjeto)
        {
            if (Session["s_permiso"] != null)
            {
                Utility oUtil = new Utility();
                Permiso = oUtil.VerificaPermisos((ArrayList)Session["s_permiso"], sObjeto);
                switch (Permiso)
                {
                    case 0: Response.Redirect("../AccesoDenegado.aspx", false); break;
                    case 1:
                        {
                            btnNuevo.Visible = false;
                            gvLista.Columns[5].Visible = false;
                        }
                        break;
                    case 2: btnNuevo.Visible = true; break;

                }
            }
            else
                Response.Redirect("../FinSesion.aspx", false);

        }

       

        private object LeerDatos(string tipo)
        {
            string m_condicion = " 1=1 ";
            string m_condicionPersona = "";
           
          
            if (txtNumero.Text != "") m_condicion += " and IDCASOFILIACION =" + txtNumero.Text.Trim();
            if (txtNombre.Text != "") m_condicion += " and nombre like '%" + txtNombre.Text + "%'";
            if (txtDU.Text != "") m_condicionPersona += " and Pac.numerodocumento=" + txtDU.Text + " and Pac.idestado in (1,3)" ;

            string m_strSQL ="";
            string m_orden = "";
            if (ddlTipo.SelectedValue == "0") m_orden = " ORDER BY IDCASOFILIACION desc";
            if (ddlTipo.SelectedValue == "1") m_orden = " ORDER BY IDCASOFILIACION asc";
            if (ddlTipo.SelectedValue == "2") m_orden = " ORDER BY dateadd(dd,30,fecharegistro ) ";
            if (txtFechaDesde.Value != "")
            {
                DateTime fecha1 = DateTime.Parse(txtFechaDesde.Value);
                m_condicion += " AND fechaRegistro>= '" + fecha1.ToString("yyyyMMdd") + "'";
            }
            if (txtFechaHasta.Value != "")
            {
                DateTime fecha2 = DateTime.Parse(txtFechaHasta.Value);
                m_condicion += " AND fechaRegistro<= '" + fecha2.ToString("yyyyMMdd") + "'";
            }


            if (ddlEstado.SelectedValue == "-1")
                m_condicion += " and baja = 0 "; // solo los activos
            if (ddlEstado.SelectedValue == "0")
                m_condicion += " and idusuariocarga= 0  and idusuariovalida=0 and baja = 0"; // no procesado

            if (ddlEstado.SelectedValue == "1")
                m_condicion += " and idusuariocarga> 0  and idusuariovalida=0 and baja = 0"; // en proces o

            if (ddlEstado.SelectedValue == "2")
                m_condicion += " and idusuariovalida>0 and baja = 0"; //Terminado
            if (ddlEstado.SelectedValue == "3")
                m_condicion += " and baja = 1 "; // eliminados

            //if (ddlTipoCaso.SelectedValue != "-1")
            //    m_condicion += " and idTipoCaso =  " + ddlTipoCaso.SelectedValue;//tipo filiacion o forense

            // if (idServicio.Value=="3") // histo
            //{
                if (m_condicionPersona != "")
                { 
                    m_strSQL = @" select idCasoFiliacion,nombre,fechaRegistro,
dateadd(day, 30,fechaRegistro) as fechavencimiento 
FROM lab_casofiliacion 
where  idTipoCaso=0 
and idEfector=" + oUser.IdEfector.IdEfector.ToString() +
@" and idcasofiliacion in
(select idcasofiliacion from LAB_CasoFiliacionProtocolo C
inner join LAB_Protocolo P on C.idprotocolo = P.idprotocolo 
inner join Sys_Paciente Pac on Pac.idPaciente= P.idPaciente
where P.idEfector=" + oUser.IdEfector.IdEfector.ToString() +  m_condicionPersona + ") and " + m_condicion + m_orden;
                }
                else
                    m_strSQL = @"    select idCasoFiliacion,nombre,fechaRegistro,
dateadd(day, 30,fechaRegistro) as fechavencimiento  FROM lab_casofiliacion where idTipoCaso=0 and idEfector = " + oUser.IdEfector.IdEfector.ToString()  + "and " + m_condicion + m_orden;


            DataSet Ds = new DataSet();
            SqlConnection conn = (SqlConnection)NHibernateHttpModule.CurrentSession.Connection;
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(m_strSQL, conn);
            adapter.Fill(Ds);

             
             
            return Ds.Tables[0];
        }


  




        protected void gvLista_RowCommand1(object sender, GridViewCommandEventArgs e)
        {
            string m_parametroFiltro=  "&Nombre=" + txtNombre.Text ;
           

            if (e.CommandName != "Page")
            {
               
                switch (e.CommandName)
                {
                    case "Modificar":
                        RedireccionarsegunTipo(e.CommandArgument.ToString(), m_parametroFiltro);break;
                   


                    case "Resultados":
                        Imprimir(e.CommandArgument.ToString()); break;
                   
                    case "Auditoria":
                        ImprimirAuditoria(e.CommandArgument.ToString()); break;
                  
                    case "Carga":
                       

                        Context.Items.Add("logIn", "0");

                        Context.Items.Add("id", e.CommandArgument.ToString());
                        Context.Items.Add("Desde", "Carga");
                     
                            Server.Transfer("CasoResultadoHisto.aspx");
                      
                            break;
                
                    case "Valida":
                      
                        Context.Items.Add("id", e.CommandArgument.ToString());
                        Context.Items.Add("Desde", "Valida");
                   
                            Server.Transfer("CasoResultadoHisto.aspx");
                      


                        break;
                   
                
                 
                }
            }
        }
        private void RedireccionarsegunTipo(
    string idCaso, string parametrosFiltro)
        {
            Response.Redirect(
                "CasoHistoEdit.aspx?id=" + idCaso, false);

            Context.ApplicationInstance.CompleteRequest();
        }
       

        private DataTable GetDataSetAuditoria(string sidCaso)
        {


            
            SqlConnection conn = (SqlConnection)NHibernateHttpModule.CurrentSession.Connection;
            SqlDataAdapter adapter = new SqlDataAdapter();
        


            string m_strSQL = @"SELECT A.idCasoFiliacion AS numero,U.apellido  as username, A.fecha AS fecha, A.hora, '' as analisis, A.accion,  A.valor, A.valorAnterior 
                FROM LAB_AuditoriaCasoFiliacion AS A 
                INNER JOIN Sys_Usuario AS U ON A.idUsuario = U.idUsuario
                where A.idCasoFiliacion = " + sidCaso+" ORDER BY A.idAuditoriaCasoFiliacion";

                DataSet Ds1 = new DataSet();
                adapter.SelectCommand = new SqlCommand(m_strSQL, conn);
                adapter.Fill(Ds1, "auditoria");


                DataTable data = Ds1.Tables[0];
                return data;
          


        }

        private void ImprimirAuditoria(string v)
        {
            DataTable dtAuditoria = GetDataSetAuditoria(v);
            if (dtAuditoria.Columns.Count > 2)
            {
              
                ParameterDiscreteValue encabezado1 = new ParameterDiscreteValue();
                encabezado1.Value = oC.EncabezadoLinea1;

                ParameterDiscreteValue encabezado2 = new ParameterDiscreteValue();
                encabezado2.Value = oC.EncabezadoLinea2;

                ParameterDiscreteValue encabezado3 = new ParameterDiscreteValue();
                encabezado3.Value = oC.EncabezadoLinea3;


                oCr.Report.FileName = "..\\Informes\\AuditoriaCasoFiliacion.rpt";
                oCr.ReportDocument.SetDataSource(dtAuditoria);
                oCr.ReportDocument.ParameterFields[0].CurrentValues.Add(encabezado1);
                oCr.ReportDocument.ParameterFields[1].CurrentValues.Add(encabezado2);
                oCr.ReportDocument.ParameterFields[2].CurrentValues.Add(encabezado3);
                oCr.DataBind();

                oCr.ReportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, "Auditoria_Caso" +v);



            }
            else
            {
                string popupScript = "<script language='JavaScript'> alert('No se encontraron datos para el numero de protocolo ingresado.'); </script>";
                Page.RegisterStartupScript("PopupScript", popupScript);
            }

        }

        private void Imprimir(string id)
        {


            Business.Data.Laboratorio.CasoFiliacion oRegistro = new Business.Data.Laboratorio.CasoFiliacion();
            oRegistro = (Business.Data.Laboratorio.CasoFiliacion)oRegistro.Get(typeof(Business.Data.Laboratorio.CasoFiliacion), int.Parse(id));
       
            CrystalReportSource oCr = new CrystalReportSource();

          
                oCr.Report.FileName = "ResultadoHisto.rpt";
            oCr.ReportDocument.SetDataSource(oRegistro.getResultadoHLA(oC.IdHistocompatibilidad));
            

            oCr.DataBind();

            oRegistro.GrabarAuditoria("Imprime Resultado", int.Parse(Session["idUsuario"].ToString()),"");

         

            oCr.ReportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, "Resultado_" + oRegistro.Nombre.Trim()  );


        }
        //private void Eliminar(object idItem)
        //{ 
        //    Business.Data.Laboratorio.CasoFiliacion oRegistro = new Business.Data.Laboratorio.CasoFiliacion();
        //    oRegistro = (Business.Data.Laboratorio.CasoFiliacion)oRegistro.Get(typeof(Business.Data.Laboratorio.CasoFiliacion), int.Parse(idItem.ToString()));
           
        //    if (oRegistro.IdUsuarioCarga==0)
        //    { 
        //    oRegistro.Baja = true;
        //        oRegistro.IdUsuarioRegistro = oUser.IdUsuario;
        //    oRegistro.FechaRegistro = DateTime.Now;

        //    oRegistro.Save();

        //    oRegistro.GrabarAuditoria("Elimina Caso",oUser.IdUsuario,"");
        //    }
        //    else
        //        estatus.Text = "No es posible eliminar. Tiene registros vinculados";
        //}

       

        protected void gvLista_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            Session.Contents.Remove("idUsuarioValida");

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Business.Data.Laboratorio.CasoFiliacion oRegistro = new Business.Data.Laboratorio.CasoFiliacion();
                oRegistro = (Business.Data.Laboratorio.CasoFiliacion)oRegistro.Get(typeof(Business.Data.Laboratorio.CasoFiliacion), int.Parse(this.gvLista.DataKeys[e.Row.RowIndex].Value.ToString()));


                LinkButton CmdModificar = (LinkButton)e.Row.Cells[4].Controls[1];
                CmdModificar.CommandArgument = this.gvLista.DataKeys[e.Row.RowIndex].Value.ToString();
                CmdModificar.CommandName = "Modificar";
                CmdModificar.ToolTip = "Modificar";

              

                LinkButton CmdEliminar = (LinkButton)e.Row.Cells[5].Controls[1];
                CmdEliminar.CommandArgument = this.gvLista.DataKeys[e.Row.RowIndex].Value.ToString();
                CmdEliminar.CommandName = "Eliminar";
                CmdEliminar.ToolTip = "Eliminar";


               
                LinkButton CmdResultados = (LinkButton)e.Row.Cells[6].Controls[1];
                CmdResultados.CommandArgument = this.gvLista.DataKeys[e.Row.RowIndex].Value.ToString();
                CmdResultados.CommandName = "Resultados";
                CmdResultados.ToolTip = "Resultados";
          


                LinkButton CmdAuditoria = (LinkButton)e.Row.Cells[7].Controls[1];
                CmdAuditoria.CommandArgument = this.gvLista.DataKeys[e.Row.RowIndex].Value.ToString();
                CmdAuditoria.CommandName = "Auditoria";
                CmdAuditoria.ToolTip = "Auditoria";
               

                LinkButton CmdCarga = (LinkButton)e.Row.Cells[8].Controls[1];
                CmdCarga.CommandArgument = this.gvLista.DataKeys[e.Row.RowIndex].Value.ToString();
                CmdCarga.CommandName = "Carga";
                CmdCarga.ToolTip = "Carga";
               
                LinkButton CmdValida = (LinkButton)e.Row.Cells[9].Controls[1];
                CmdValida.CommandArgument = this.gvLista.DataKeys[e.Row.RowIndex].Value.ToString();
                CmdValida.CommandName = "Valida";
                CmdValida.ToolTip = "Valida";

              
                

                    if (Permiso == 1)
                {
                    //CmdBaseFA.Visible = false;
                    CmdEliminar.Visible = false;
                    CmdModificar.ToolTip = "Consultar";
                   
                }
                     
                  
                 


                if (oRegistro.Baja) //esta dado de baja
                {
                    //CmdBaseFA.Visible = false;
                    CmdEliminar.Visible = false;
                    CmdModificar.Text = "Consultar"; CmdModificar.Visible = VerificaPermisosObjeto("Modificar Caso");
          ///          CmdCaratula.Visible = false;
                    CmdCarga.Visible = false;
                    CmdResultados.Visible = false;
                    //CmdAuditoria.Visible = true;
                    CmdAuditoria.Visible = VerificaPermisosObjeto("Auditoria Caso");
                    CmdValida.Visible = false;
                    Label CountryNameLabel = (Label)e.Row.FindControl("lblNumero");
                    CountryNameLabel.CssClass = "label label-default";

                }
                else
                {
                   

                    if (oRegistro.IdUsuarioValida > 0)
                    {
                        //CmdResultados.Visible = true;
                        CmdCarga.Visible = false;///si ya fue validado no se puede cargar
                       CmdResultados.Visible = VerificaPermisosObjeto("Imprimir Resultado");
                        

                        Label CountryNameLabel = (Label)e.Row.FindControl("lblNumero");
                        CountryNameLabel.CssClass = "label label-success";

                        CmdModificar.Text = "Consultar";
                        CmdEliminar.Visible = false;
                        
                       


                    }
                    else
                    {
                        CmdAuditoria.Visible = VerificaPermisosObjeto("Auditoria Caso");
                        CmdCarga.Visible = VerificaPermisosObjeto("Carga Resultados");
                        CmdValida.Visible = VerificaPermisosObjeto("Valida Resultados");
                        CmdResultados.Visible = false;

                      //else
                      //    CmdPrefactura.Visible = false;
                      CmdModificar.Visible = VerificaPermisosObjeto("Modificar Caso");
                        CmdEliminar.Visible = true;
                        //e.Row.Cells[0].BackColor = Color.Red;// pendiente
                        Label CountryNameLabel = (Label)e.Row.FindControl("lblNumero");
                        CountryNameLabel.CssClass = "label label-danger";
                        //e.Row.Cells[0].CssClass = "label label-danger";
                        if (oRegistro.IdUsuarioCarga > 0)
                        {
                            Label CountryNameLabel1 = (Label)e.Row.FindControl("lblNumero");
                            CountryNameLabel1.CssClass = "label label-warning";
                        }
                        //e.Row.Cells[0].CssClass = "label label-warning";
                        //e.Row.Cells[0].BackColor = Color.Yellow;// en proceso.
                    }

                 
                }


                //CmdModificar.Visible = VerificaPermisosObjeto("Modificar Caso");
                //CmdResultados.Visible = VerificaPermisosObjeto("Imprimir Resultado");
                //CmdAuditoria.Visible = VerificaPermisosObjeto("Auditoria Caso");
                //CmdCarga.Visible = VerificaPermisosObjeto("Carga Resultados");

                //CmdValida.Visible = VerificaPermisosObjeto("Valida Resultados");

              gvLista.DataKeys[e.Row.RowIndex].Value.ToString();

                

            }  

        }

        private bool VerificaPermisosObjeto(string objeto)
        {
            if (Session["s_permiso"] == null)
                return false;

            Utility oUtil = new Utility();

            int permisoObjeto = oUtil.VerificaPermisos(
                (ArrayList)Session["s_permiso"], objeto);

            return permisoObjeto == 1 || permisoObjeto == 2;
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

       

        protected void gvLista_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvLista.PageIndex = e.NewPageIndex;

            int currentPage = gvLista.PageIndex+1;


            CurrentPageLabel.Text = "Página " + currentPage.ToString() +
              " de " + gvLista.PageCount.ToString();
            //if (idServicio.Value == "3")

                CargarGrillaMedula();
            //else
            //    CargarGrilla();

           
        }

      

        protected void ddlTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }

        protected void ddlArea_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }

    

        protected void ddlServicio_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }

        protected void ddlArea_SelectedIndexChanged1(object sender, EventArgs e)
        {
            CargarDatos();
        }

        
        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            Response.Redirect("CasoHistoEdit.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
        

        protected void ddlEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarDatos();

        }

        private void CargarDatos()
        {
            gvLista.PageIndex = 0;
            CargarGrillaMedula();
            CurrentPageLabel.Text = " ";
        }
    }
}
