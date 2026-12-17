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
using Business.Data.Laboratorio;
using System.Data.SqlClient;
using Business;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using System.IO;
using NHibernate;
using NHibernate.Expression;
using Business.Data;
using System.Text;

namespace WebLab.Derivaciones
{
    public partial class InformeList3 : System.Web.UI.Page
    {
        public Usuario oUser = new Usuario();
        //public CrystalReportSource oCr = new CrystalReportSource();
        //Configuracion oCon = new Configuracion();
        private Random random = new Random();
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Session["idUsuario"] != null)
            {
                oUser = (Usuario)oUser.Get(typeof(Usuario), int.Parse(Session["idUsuario"].ToString()));
                //oCr.Report.FileName = "";
                //oCr.CacheDuration = 0;
                //oCr.EnableCaching = false;
            }
            else Response.Redirect("../FinSesion.aspx", false);

        }
        //protected void Page_Unload(object sender, EventArgs e)
        //{
        //    if (this.oCr.ReportDocument != null)
        //    {
        //        this.oCr.ReportDocument.Close();
        //        this.oCr.ReportDocument.Dispose();
        //    }
        //}
        protected void Page_Load(object sender, EventArgs e)
        {
          
            if (Session["idUsuario"] != null)
            {
                if (!Page.IsPostBack)
                {
                    oUser = (Usuario)oUser.Get(typeof(Usuario), int.Parse(Session["idUsuario"].ToString()));
                    SetToken();
                    PreventingDoubleSubmit(btnGuardar);

                    Inicializar();
                    //CargarListas();
                    
                    //if (Request["Tipo"] == "Alta")
                    //{
                    //    int estado = Convert.ToInt32(Request["Estado"]);
                    //    activarControles(estado == 0 || estado == 2);
                    //    pnlNroLote.Visible = false;
                    //    HyperLink1.NavigateUrl = "~/Derivaciones/Derivados2.aspx?tipo=informe";
                    //}
                    //else
                    //{
                    //    if (Request["Tipo"] == "Modifica")
                    //    {
                    //        activarControles(true);
                    //        lblNroLote.Text = "NUMERO DE LOTE " + Convert.ToInt32(Request["idLote"]);
                    //        pnlNroLote.Visible = true;
                    //        HyperLink1.NavigateUrl = "~/Derivaciones/GestionarLote.aspx";
                    //        ddlEstado.SelectedIndex = 2;
                    //        ddlMotivoCancelacion.Enabled = false;
                    //        lnkPDF.Visible = false; //24.08.2026 Corrige BUG: en modificacion de lote no existe el request por lo que da error al imprimir
                    //        btnAgregarDeterminaciones.Visible = true;
                    //        HFIdLote.Value = Request["idLote"].ToString();
                    //        HFIdEfectorDerivacion.Value = Request["Destino"].ToString();
                    //    }

                    //}
                    CargarGrilla();
                    //habilitarImpresion(); //solo para derivaciones anteriores a lote
                }
                
            }
            else
            {
                Response.Redirect("../FinSesion.aspx", false);
            }

        }
        private void Inicializar()
        {
            LoteDerivacion oLote;
         ///   Efector oEfector; //Caro: no es necesario instanciar
            switch (Request["Tipo"])
            {
                case "Alta":
                    pnlNroLote.Visible = false;

                    lblTitulo.Text = "NUEVO LOTE";
                    pnlDescripcionLote.Visible = false;
                   
                    HyperLink1.NavigateUrl = "~/Derivaciones/Derivados2.aspx?tipo=informe";

                    gvLista.Visible = true;
                    gvListaEdit.Visible = false;

                    if (Request["Estado"].ToString() == "2")
                        btnNoEnviado.Visible = false;
                    break;

                case "Modifica":
                    oLote = (LoteDerivacion)new LoteDerivacion().Get(typeof(LoteDerivacion), "IdLoteDerivacion", int.Parse(Request["idLote"].ToString()));
                    ///Caro: no es necesario instanciar oefector ya que el dato del nombre ya lo tenemos con oLote.IdEfectorDestino.Nombre
                    ///  oEfector = (Efector)new Efector().Get(typeof(Efector), "IdEfector", oLote.IdEfectorDestino.IdEfector);

                    pnlNroLote.Visible = true;

                    lblTitulo.Text = "MODIFICACION DE LOTE ";
                    pnlDescripcionLote.Visible = true;
                    lblNroLote.Text = oLote.IdLoteDerivacion.ToString();
                    lblEstadoLote.Text = oLote.descripcionEstadoLote();
                    lblSubTitulo.Text = oLote.IdEfectorDestino.Nombre;/// oEfector.Nombre;

                    HyperLink1.NavigateUrl = "~/Derivaciones/LoteList.aspx?Parametros=" + Request["Parametros"].ToString();

                    btnAgregarDeterminaciones.Visible = (oLote.Estado == 1);
                    btnGuardar.Visible = false;
                    btnNoEnviado.Visible = false;
                    btnExcluir.Visible = true;

                    HFIdLote.Value = Request["idLote"].ToString();
                    HFIdEfectorDerivacion.Value = oLote.IdEfectorDestino.IdEfector.ToString();

                    gvLista.Visible = false;
                    gvListaEdit.Visible = true;


                    break;

                case "Consulta":

                    oLote = (LoteDerivacion)new LoteDerivacion().Get(typeof(LoteDerivacion), "IdLoteDerivacion", int.Parse(Request["idLote"].ToString()));
                    ///Caro: no es necesario instanciar oefector ya que el dato del nombre ya lo tenemos con oLote.IdEfectorDestino.Nombre
                    ///oEfector = (Efector)new Efector().Get(typeof(Efector), "IdEfector", oLote.IdEfectorDestino.IdEfector);

                    pnlNroLote.Visible = true;

                    lblTitulo.Text = "CONSULTA DE LOTE ";
                    pnlDescripcionLote.Visible = true;
                    lblNroLote.Text = oLote.IdLoteDerivacion.ToString();
                    lblSubTitulo.Text = oLote.IdEfectorDestino.Nombre;/// oEfector.Nombre;
                    lblEstadoLote.Text = oLote.descripcionEstadoLote();
                    HyperLink1.NavigateUrl = "~/Derivaciones/LoteList.aspx?Parametros=" + Request["Parametros"].ToString();

                    btnAgregarDeterminaciones.Visible = false;
                    btnGuardar.Visible = false;
                    btnNoEnviado.Visible = false;
                    btnExcluir.Visible = false;

                    gvLista.Visible = false;
                    gvListaEdit.Visible = true;
                    gvListaEdit.Columns[0].Visible = false;

                    linkSeleccionar.Visible = false;

                    break;
            }

        }
        private void PreventingDoubleSubmit(Button button)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("if (typeof(Page_ClientValidate) == ' ') { ");
            sb.Append("var oldPage_IsValid = Page_IsValid; var oldPage_BlockSubmit = Page_BlockSubmit;");
            sb.Append("if (Page_ClientValidate('" + button.ValidationGroup + "') == false) {");
            sb.Append(" Page_IsValid = oldPage_IsValid; Page_BlockSubmit = oldPage_BlockSubmit; return false; }} ");
            sb.Append("this.value = 'Procesando...';");
            sb.Append("this.disabled = true;");
            sb.Append(ClientScript.GetPostBackEventReference(button, null) + ";");
            sb.Append("return true;");

            string submit_Button_onclick_js = sb.ToString();
            button.Attributes.Add("onclick", submit_Button_onclick_js);
        }

        private bool IsTokenValid()
        {
            bool result = double.Parse(hidToken.Value) == ((double)Session["NextToken"]);
            SetToken();
            return result;
        }

        private void SetToken()
        {
            double next = random.Next();
            hidToken.Value = next + "";
            Session["NextToken"] = next;
        }

        protected void gvLista_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton CmdEliminar = (LinkButton)e.Row.Cells[11].Controls[1];
                //La key podria ser compuesta this.gvLista.DataKeys[e.Row.RowIndex].Value.ToString();
              
                CmdEliminar.CommandArgument = gvLista.DataKeys[e.Row.RowIndex].Value.ToString();
                CmdEliminar.CommandName = "Eliminar";

                int estado = Convert.ToInt32(((Label)(e.Row.Cells[0].FindControl("lbl_estado"))).Text);
                if (Request["Tipo"] == "Modifica" )
                {
                    if( estado != 0 ) //Solo se elimina cuando no esta asociado a un lote
                       CmdEliminar.Visible = false;

                   /* if(estado == 4)  { // 3.12.2026 Derivaciones Pendientes para derivar se pueden sacar del lote
                        CheckBox chkStatus = (CheckBox)e.Row.FindControl("CheckBox1");

                        if (chkStatus != null)
                            chkStatus.Attributes.Add("onclick", "return confirm('Al desmarcar la determinacion se excluirá del lote.')");
                    }*/ //En esta version no se excluye una determinacion de esta manera
            }


        }
        }
        protected void gvLista_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Eliminar")
            {
                GridViewRow row = ((Control)e.CommandSource).NamingContainer as GridViewRow;

                if (row == null)
                    return;
                
                Eliminar(e.CommandArgument);
                CargarGrilla();

            }
        }

        private void Eliminar(object detalle)
        {
            string[] idDetalles = detalle.ToString().Split('|');

            foreach (string idDetalleProtocolo in idDetalles)
            {
                DetalleProtocolo oDetalle = (DetalleProtocolo)new DetalleProtocolo().Get(typeof(DetalleProtocolo), int.Parse(idDetalleProtocolo));
                
                ISession m_session = NHibernateHttpModule.CurrentSession;
                ICriteria crit = m_session.CreateCriteria(typeof(Business.Data.Laboratorio.Derivacion));
                crit.Add(Expression.Eq("IdDetalleProtocolo", oDetalle));
                object oDerivacion = crit.UniqueResult();


                if (oDerivacion != null) {
                    oDetalle.GrabarAuditoriaDetalleProtocolo("Elimina Derivado", oUser.IdUsuario);
                    oDetalle.ResultadoCar = oDetalle.ResultadoCar.Replace(" - Pendiente de derivar", ""); 
                    oDetalle.Save();
                    ((Derivacion)(oDerivacion)).Delete();
                }
                
            }
            
        }
        #region carga
       
        //private void CargarListas()
        //{
        //    Utility oUtil = new Utility();
        //    string connReady = ConfigurationManager.ConnectionStrings["SIL_ReadOnly"].ConnectionString; ///Performance: conexion de solo lectura

        //    // Estados de las derivaciones
        //    string m_ssql = "SELECT idEstado, descripcion FROM LAB_DerivacionEstado where baja=0 and idEstado in (2,4) ";
        //    oUtil.CargarCombo(ddlEstado, m_ssql, "idEstado", "descripcion", connReady);
        //    ddlEstado.Items.Insert(0, new ListItem("--Seleccione--", "0"));

        //    oUtil = new Utility();
        //    //Motivos de cancelacion LAB-75
        //    m_ssql = "SELECT idMotivo, descripcion FROM LAB_DerivacionMotivoCancelacion WHERE baja = 0";
        //    oUtil.CargarCombo(ddlMotivoCancelacion, m_ssql, "idMotivo", "descripcion", connReady);
        //    ddlMotivoCancelacion.Items.Insert(0, new ListItem("--Seleccione--", "0"));

        //    rvMotivoCancelacion.Enabled = false; //inicio no obligatorio, cambia a obligatorio cuando seleccione el estado "No Enviado".

        //}
        //private void habilitarImpresion()
        //{
        //    if (Convert.ToInt32(Request["Estado"]) == 1)
        //    {
        //        gvLista.Columns[11].Visible = true;
        //        lnkPDF.Visible = true;
        //        ddlMotivoCancelacion.Enabled = false;
        //    }
        //    else
        //    {
        //        gvLista.Columns[11].Visible = false;
        //        lnkPDF.Visible = false;
        //    }
        //}
        //private void limpiarForm()
        //{
        //    txtObservacion.Text = string.Empty;
        //    ddlMotivoCancelacion.SelectedIndex = 0;
        //    ddlEstado.SelectedIndex = 0;
        //}

        //private void activarControles(bool valor)
        //{
        //    btnGuardar.Enabled = valor;
        //    txtObservacion.Enabled = valor;
        //    lnkMarcar.Enabled = valor;
        //    lnkDesMarcar.Enabled = valor;
        //    ddlMotivoCancelacion.Enabled = valor;
        //    ddlEstado.Enabled = valor;
        //}

        private void CargarGrilla()
        {

            //gvLista.DataSource = GetDataSet("", Request["Tipo"] );
            //gvLista.DataBind();


            //if (gvLista.Rows.Count <= 0)
            //    activarControles(false);
            //else//si actualiza la grilla despues de cargar determinaciones
            //{
            //    if(Request["Tipo"] == "Modifica")
            //        activarControles(true); 
            //}

            //CantidadRegistros.Text = gvLista.Rows.Count.ToString() + " registros encontrados";

            if (Request["Tipo"] == "Alta")
            {
                gvLista.DataSource = GetDataSet();
                gvLista.DataBind();
                CantidadRegistros.Text = gvLista.Rows.Count.ToString() + " registros encontrados";
            }
            else
            {
                gvListaEdit.DataSource = GetDataSet();
                gvListaEdit.DataBind();
                CantidadRegistros.Text = gvListaEdit.Rows.Count.ToString() + " registros encontrados";
            }

        }

        public DataTable GetDataSet()
        {
            //20.08.2026 Derivacion automatica
            //Para los casos donde un analisis compuesto tiene mas de una determinacion simple con derivacion automatica
            // agrupo con pipe los idDetalles a derivar pero solo muestro 1 derivacion 

            string m_strSQL = " SELECT " +
                     " STUFF(( " +
                     "     SELECT '|' + CAST(v2.idDetalleProtocolo AS varchar(20)) " + //si tengo varios iddetalle del mismo iditem los agrupo
                     "     FROM vta_LAB_Derivaciones v2 " +
                     "     WHERE v2.idProtocolo = vta.idProtocolo " +
                     "       AND v2.idItem = vta.idItem " +
                     "     FOR XML PATH('') " +
                     " ), 1, 1, '') AS idDetalleProtocolo, " +
                     " estado, numero, convert(varchar(10), fecha,103) as fecha, dni, " +
                     " apellido + ' '+ nombre as paciente, determinacion,  username, " +
                     " fechaNacimiento as edad, unidadEdad, sexo, " +
                     " solicitante as especialista, isnull(idlote,0) as idLote ";

            switch (Request["Tipo"])
            {

                //case "pdf":
                //    m_strSQL += " , idTipoServicio , TipoProducto , de.descripcion as estadoDerivacion";
                //    m_strSQL += " FROM  vta_LAB_Derivaciones vta ";
                //    m_strSQL += " inner join LAB_DerivacionEstado de on de.idEstado = vta.estado ";
                //    m_strSQL += " WHERE " + Request["Parametros"].ToString() +
                //               "  and estado= " + int.Parse(Request["Estado"]) +
                //               "  and idDetalleProtocolo in (" + s_lista.Replace("|", ",") + ") ";
                //    m_strSQL += @" GROUP BY
                //                    vta.idProtocolo, vta.idItem, vta.estado, vta.numero,  vta.fecha,  vta.dni, vta.apellido, vta.nombre, vta.determinacion, vta.efectorderivacion,
                //                    vta.username, vta.fechaNacimiento, vta.unidadEdad,  vta.sexo, vta.observacion, vta.solicitante, vta.idlote,
                //                    idTipoServicio, TipoProducto,  de.descripcion ";

                //    m_strSQL += " ORDER BY efectorDerivacion,numero ";
                //    break;
                case "Alta":
                    m_strSQL += "   , observacion, efectorderivacion, isnull(mot.descripcion,'') as motivo ";
                    m_strSQL += " FROM  vta_LAB_Derivaciones vta ";
                    m_strSQL += " LEFT JOIN LAB_DerivacionMotivoCancelacion mot on mot.idMotivo = vta.idMotivoCancelacion ";
                    m_strSQL += " WHERE " + Request["Parametros"].ToString();

                    if (Request["Estado"] == "-1") // estado pendiente de derivar y No enviado
                        m_strSQL += " AND estado IN (0,2) ";
                    else
                        m_strSQL += " AND estado IN ( " + Request["Estado"] + " ) ";

                    m_strSQL += " and isnull(idlote,0) = 0 "; //que traiga derivaciones sin lote

                    m_strSQL += @" GROUP BY
                                    vta.idProtocolo, vta.idItem, vta.estado, vta.numero,  vta.fecha,  vta.dni, vta.apellido, vta.nombre, vta.determinacion, vta.efectorderivacion,
                                    vta.username, vta.fechaNacimiento, vta.unidadEdad,  vta.sexo, vta.observacion, vta.solicitante, vta.idlote,
                                    mot.descripcion ";
                    m_strSQL += " ORDER BY numero ";
                    break;

                case "Modifica":
                case "Consulta":
                    m_strSQL += " FROM  vta_LAB_Derivaciones vta ";
                    m_strSQL += " WHERE   idLote= " + Request["idLote"];
                    m_strSQL += @" GROUP BY
                                vta.idProtocolo, vta.idItem, vta.estado, vta.numero,  vta.fecha,  vta.dni, vta.apellido, vta.nombre, vta.determinacion,
                                vta.username, vta.fechaNacimiento, vta.unidadEdad,  vta.sexo,  vta.solicitante, vta.idlote";
                    m_strSQL += " ORDER BY numero ";
                    break;

            }


            DataSet Ds = new DataSet();
            SqlConnection conn = (SqlConnection)NHibernateHttpModule.CurrentSession.Connection;
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(m_strSQL, conn);
            adapter.Fill(Ds);
            return Ds.Tables[0];
        }
   /*    public DataTable GetDataSet_old(string s_lista, string s_donde)
        {
            
            int estado = Convert.ToInt16(Request["Estado"]);
            string motivoCancelacion = "";
            string tiposProducto = "";
            string strDer = "";
            if (s_donde == "")
                motivoCancelacion = " , isnull(mot.descripcion,'') as motivo ";
            else
            { 
                tiposProducto = " , idTipoServicio , TipoProducto ";
                strDer = ", de.descripcion as estadoDerivacion";
            }

            string m_strSQL = " SELECT  idDetalleProtocolo, estado, numero, convert(varchar(10), fecha,103) as fecha, dni, " +
            " apellido + ' '+ nombre as paciente, determinacion, efectorderivacion, username, fechaNacimiento as edad, unidadEdad, sexo, observacion , " +
            " solicitante as especialista , isnull(idlote,0) as idLote " + motivoCancelacion + tiposProducto + strDer +
            " FROM  vta_LAB_Derivaciones vta ";

            if (s_donde == "")
                m_strSQL += " left join LAB_DerivacionMotivoCancelacion mot on mot.idMotivo = vta.idMotivoCancelacion ";
            else
                m_strSQL += " inner join LAB_DerivacionEstado de on de.idEstado = vta.estado ";

            m_strSQL +=  " WHERE ";

            if (s_donde == "")
            {
                if (Request["Tipo"] == "Alta")
                {
                    m_strSQL += Request["Parametros"].ToString() + "  and estado = "+ estado;
                    if (estado == 0)//Pendiente de derivar , no tiene que tener lote asociado 
                    {
                        m_strSQL += " and isnull(idlote,0) = 0 "; //Si se de alta un nuevo Lote, que no traiga determinaciones con lote
                    }
                    m_strSQL += " ORDER BY efectorDerivacion,numero ";


                }
                else
                {
                    if (Request["Tipo"] == "Modifica")
                    {

                        m_strSQL +=
                           "    (" +
                               "     (estado = 0 and isnull(idlote,0) = 0 " +//Traer derivaciones pendientes por si se necesitan agregar 
                               "       and idEfectorDerivacion = " + Request["Destino"] + " and idEfector = " + oUser.IdEfector.IdEfector + ")   " +
                               "  or (estado = 4 and idLote= " + Request["idLote"] + ")" + //y ya cargadas en el lote por si se necesitan dejar nuevamente como pendiente
                                  ")" +
                         " ORDER BY estado desc, efectorDerivacion,numero desc";
                    }

                }
            }
            else
            {
                //es PDF de Control
                m_strSQL += Request["Parametros"].ToString() +
                "  and estado= " + estado +
                "  and idDetalleProtocolo in (" + s_lista + ") "+
                " ORDER BY efectorDerivacion,numero ";
            }
               
            DataSet Ds = new DataSet();
            SqlConnection conn = (SqlConnection)NHibernateHttpModule.CurrentSession.Connection;
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(m_strSQL, conn);
            adapter.Fill(Ds);
            return Ds.Tables[0];
        }*/

        protected string CargarImagenEstado(int estado)
        {
            switch (estado)
            {
                case 0:
                    return "~/App_Themes/default/images/pendiente.png";
                case 1:
                    return "~/App_Themes/default/images/enviado.png";
                case 2:
                    return "../App_Themes/default/images/block.png";
                case 4:
                    return "../App_Themes/default/images/reloj-de-arena.png";
                default:
                    return "";
                    //case 3 es Recibido! 16/01/2025
            }
        }

        protected bool HabilitarCheck(int estado, int idLote)
        {
            switch (estado)
            {
                case 0: //Pendiente de derivar
                    return true;
                case 1: //Enviado
                        //if(idLote == 0) //Son enviados sin lote, corresponde a version anterior
                        //{
                        //    return true; //se habilita el check para que puedan seleccionar al imprimir
                        //}
                        //else
                        //{
                        //    return false;
                        //}
                    return true; //Para que puedan imprimir el pdf de control
                case 2: //No Enviado
                    return true;
                case 3: //Recibido
                    return false;
                case 4: //Pendiente para enviar
                    return true; //ya tiene generado un lote, pero se puede editar
                default:
                    return false;
            }
        }

        protected bool HacerCheck(int estado)
        {
            if (Request["Tipo"] == "Modifica")
            {
                if (estado == 4)
                {
                    return true; //Dejar checkeados aquellos que ya estan en el lote
                }
                else
                {
                    return false;
                }
            }
            else
                return false;

        }


        #endregion


        #region Guardar
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Session["idUsuario"] != null)
            {
                if (Page.IsValid && IsTokenValid())
                {
                    //Se verifica que se hayan realizados cambios
                    //if (hdnDatosModificados.Value == "false")
                    //{
                    //   ScriptManager.RegisterStartupScript(this, GetType(), "noHuboCambios", "alert('No hay cambios para guardar');", true);
                    //}
                    //else

                    int idUsuario = int.Parse(Session["idUsuario"].ToString());
                    Usuario oUser = new Usuario();
                    oUser = (Usuario)oUser.Get(typeof(Usuario), idUsuario);
                    LoteDerivacion lote = new LoteDerivacion();

                    if (Request["Tipo"] == "Alta")
                    {
                        lote = GenerarLote(oUser.IdUsuario);
                        //Guardar(lote); 

                        //if (Request["Tipo"] == "Modifica")
                        //    lote.GrabarAuditoriaLoteDerivacion("Modifica", idUsuario);//Se guarda auditoria de modificacion de lote

                        //CargarGrilla();
                        //limpiarForm();
                    }
                    else
                    {
                        //if (Request["Tipo"] == "Alta")
                        //{    //Genera Lote y cambia determinaciones
                        //    lote = GenerarLote(oUser.IdUsuario);
                        //}
                        //else
                        {
                            if (Request["Tipo"] == "Modifica")
                            {
                                lote = (LoteDerivacion)lote.Get(typeof(LoteDerivacion), "IdLoteDerivacion", Request["idLote"]);
                                lote.GrabarAuditoriaLoteDerivacion("Modifica", idUsuario);//Se guarda auditoria de modificacion de lote
                            }
                        }
                    }
                    Guardar(lote);
                    Response.Redirect("NuevoLote.aspx?Lote=" + lote.IdLoteDerivacion + "&Tipo=" + (Request["Tipo"]).ToString(), false);

                }

            }
            else
            {
                Response.Redirect("../FinSesion.aspx", false);
            }
            
            
        }

        private Business.Data.Laboratorio.LoteDerivacion GenerarLote(int idUsuario)
        {
            Efector d_efector = new Efector();
            d_efector = (Efector)d_efector.Get(typeof(Efector), Convert.ToInt32(Request["Destino"]));

            Business.Data.Laboratorio.LoteDerivacion lote = new Business.Data.Laboratorio.LoteDerivacion();
            lote.IdEfectorDestino = d_efector;
            lote.IdEfectorOrigen = oUser.IdEfector;
            lote.IdUsuarioRegistro = idUsuario;
            lote.Estado = 1; //"CREADO" Segun tabla LAB_LoteDerivacionEstado
            lote.Save();

            //Se guarda auditoria de creacion de lote
            lote.GrabarAuditoriaLoteDerivacion(lote.descripcionEstadoLote(), idUsuario);// LAB-54 Sacar la palabra "Estado: xxxxx"
            return lote;
        }

        private void Guardar(LoteDerivacion lote)
        {
            if (Session["idUsuario"] != null)
            {
                foreach (GridViewRow row in gvLista.Rows)
                {
                    if (((CheckBox)(row.Cells[0].FindControl("CheckBox1"))).Checked)
                    {
                        int estado = Convert.ToInt32(((Label)(row.Cells[0].FindControl("lbl_estado"))).Text);

                        string[] idDetalles = gvLista.DataKeys[row.RowIndex].Value.ToString().Split('|');//20.08.2026 Para los casos donde un analisis compuesto tiene mas de una determinacion simple con derivacion automatica, "desarmo" el pipe
                        foreach (string idDetalleProtocolo in idDetalles)
                        {
                            DetalleProtocolo oDetalle = (DetalleProtocolo)new DetalleProtocolo().Get(typeof(DetalleProtocolo), int.Parse(idDetalleProtocolo));
                            string accion = Request["Tipo"].ToString();

                            ISession m_session = NHibernateHttpModule.CurrentSession;
                            ICriteria crit = m_session.CreateCriteria(typeof(Derivacion));
                            crit.Add(Expression.Eq("IdDetalleProtocolo", oDetalle));

                            IList lista = crit.List();
                            if (lista.Count > 0)
                            {
                                string resultadoDerivacion = "";
                                string resultadoCar = LimpiarEstadoDerivacion(oDetalle.ResultadoCar);
                                //Guardar Crea lote, el estado de derivacion disponible solo es "Pendiente para enviar "
                                resultadoDerivacion = (resultadoCar == "")  ? "Pendiente para enviar " : resultadoCar + " - Pendiente para enviar";

                                oDetalle.ResultadoCar = resultadoDerivacion;
                                oDetalle.ConResultado = true;
                                oDetalle.IdUsuarioResultado = oUser.IdUsuario;
                                oDetalle.FechaResultado = DateTime.Now;
                                oDetalle.Save();


                                foreach (Derivacion oDeriva in lista)
                                {
                                    oDeriva.Estado = 4;
                                    oDeriva.IdUsuarioRegistro = oUser.IdUsuario;
                                    oDeriva.FechaRegistro = DateTime.Now;
                                    oDeriva.FechaResultado = DateTime.Parse("01/01/1900");
                                    oDeriva.Idlote = lote.IdLoteDerivacion;
                                    oDeriva.IdMotivoCancelacion = 0;
                                    oDeriva.Save();
                                }

                                /*Actualiza estado de protocolo*/  //20.11.2026 Actualiza validadototal
                                if (oDetalle.IdProtocolo.ValidadoTotal("Derivacion", oUser.IdUsuario))
                                {
                                    if (oDetalle.IdProtocolo.Estado < 2) oDetalle.IdProtocolo.FechaFinalizacion = DateTime.Now;//solo actualiza la fecha de finalizacion si no estaba terminado antes

                                    oDetalle.IdProtocolo.Estado = 2;  //validado total (cerrado);
                                                                      //oProtocolo.ActualizarResultados(Request["Operacion"].ToString(), int.Parse(Session["idUsuario"].ToString()));
                                    if (!oDetalle.IdProtocolo.Notificarresultado) // no se notifica a sips
                                        oDetalle.IdProtocolo.Estado = 3; ///Accceso Restringido;
                                }
                                else
                                {

                                    if (oDetalle.IdProtocolo.EnProceso())
                                    {
                                        // oRegistro.FechaFinalizacion = DateTime.Parse("01/01/1900");
                                        oDetalle.IdProtocolo.Estado = 1;//en proceso
                                                                        // oProtocolo.ActualizarResultados(Request["Operacion"].ToString(), int.Parse(Session["idUsuario"].ToString()));
                                    }
                                    else
                                    {
                                        oDetalle.IdProtocolo.Estado = 0;
                                    }

                                }

                                //Auditoria de Alta
                                if (accion == "Alta")
                                {
                                    oDetalle.GrabarAuditoriaDetalleExtra(accion, oUser.IdUsuario, "Pendiente para enviar: Lote " + lote.IdLoteDerivacion);
                                }
                            }
                        }
                    }
                }
            }
            else
                Response.Redirect("../FinSesion.aspx", false);
        }
        private void Guardar_old(Business.Data.Laboratorio.LoteDerivacion lote)
        {
            if (Session["idUsuario"] != null)
            {
                foreach (GridViewRow row in gvLista.Rows)
                {
                    int estado = Convert.ToInt32(((Label)(row.Cells[0].FindControl("lbl_estado"))).Text);
                    bool chequeado = ((CheckBox)(row.Cells[0].FindControl("CheckBox1"))).Checked;
                    //int idLote = lote.IdLoteDerivacion;
                    int desasociaLote = -1;
                    

                    //CASOS: Se evalua el estado anterior de las determinaciones
                    // 1 - Esta chequeado -> Se asocia al lote
                    if ((estado == 0 || estado == 2 || estado == 4) && chequeado) desasociaLote = 0;
                    // 2 - No esta chequeado y tiene estado "Pendiente para enviar" (4) 
                    if (estado == 4 && !chequeado)  desasociaLote = 1;

                    
                   if(desasociaLote != -1)
                   {
                        
                        string[] idDetalles = gvLista.DataKeys[row.RowIndex].Value.ToString().Split('|');//20.08.2026 Para los casos donde un analisis compuesto tiene mas de una determinacion simple con derivacion automatica, "desarmo" el pipe
                        foreach (string idDetalleProtocolo in idDetalles)
                        {
                            DetalleProtocolo oDetalle = (DetalleProtocolo)new DetalleProtocolo().Get(typeof(DetalleProtocolo), int.Parse(idDetalleProtocolo));
                            // ActualizarDetalleProtocolo(oDetalle, lote.IdLoteDerivacion, estado, desasociaLote);
                        }
                        
                   }
                }
            }
            else 
                Response.Redirect("../FinSesion.aspx", false);
        }
		
		
	/*	    private void GuardarDerivaciones(Business.Data.Laboratorio.LoteDerivacion lote, int idUsuario)
        {
            if (Session["idUsuario"] != null)
            {
                foreach (GridViewRow row in gvLista.Rows)
                {
                    int estado = Convert.ToInt32(((Label)(row.Cells[0].FindControl("lbl_estado"))).Text);
                    bool chequeado = ((CheckBox)(row.Cells[0].FindControl("CheckBox1"))).Checked;
                    int idLote = lote.IdLoteDerivacion;
                    //CASOS: Se evalua el estado anterior de las determinaciones

                    // 1 - Esta chequeado -> Se asocia al lote
                    if ((estado == 0 || estado == 2 || estado == 4) && chequeado)
                    {
                        ActualizarDetalleProtocolo(row, idLote);
                        continue; // ✅ La línea continue; en un foreach (o cualquier bucle) salta inmediatamente al siguiente ciclo de iteración, evitando que se siga ejecutando el resto del código dentro del bucle actual.
                    }

                    // 2 - No esta chequeado y tiene estado "Pendiente para enviar" (4) 
                    if (estado == 4 && !chequeado)
                    {
                       ActualizarDetalleProtocolo(row, idLote, 1);
                       continue;
                    }
                }
            }
            else 
                Response.Redirect("../FinSesion.aspx", false);
        }
*/
      /*  private void ActualizarDetalleProtocolo(DetalleProtocolo oDetalle, int idLote, int estado,  int desasociaLote)
        {
            //int idDetalle = int.Parse(gvLista.DataKeys[row.RowIndex].Value.ToString());
            string accion = Request["Tipo"].ToString();
            //DetalleProtocolo oDetalle = (DetalleProtocolo)new DetalleProtocolo().Get(typeof(DetalleProtocolo), idDetalleProtocolo);
            //int numeroProtocolo = oDetalle.IdProtocolo.Numero;

            ISession m_session = NHibernateHttpModule.CurrentSession;
            ICriteria crit = m_session.CreateCriteria(typeof(Business.Data.Laboratorio.Derivacion));
            crit.Add(Expression.Eq("IdDetalleProtocolo", oDetalle));

            IList lista = crit.List();
            if (lista.Count > 0)
            {
                int estadoSeleccionado =  Convert.ToInt32(ddlEstado.SelectedValue);//Estado seleccionado => 2	No Enviado - 4  Pendiente para enviar
                string resultadoDerivacion="";
                string observacion = txtObservacion.Text;
                int idUsuarioRegistro = oUser.IdUsuario;  //Convert.ToInt32(Session["idUsuario"]);
                int idUsuarioResultado = oUser.IdUsuario;
                DateTime fechaDeHoy = DateTime.Now;
                DateTime fechaDeHoyDetalle = DateTime.Now;
                int MotivoCancelacion = int.Parse(ddlMotivoCancelacion.SelectedItem.Value);
                bool conResultado = true;

                string resultadoCar = LimpiarEstadoDerivacion(oDetalle.ResultadoCar);

                if (desasociaLote == 0)
                {
                    if (resultadoCar == "") //Es derivacion comun, piso resultadoCar
                        resultadoDerivacion = (estadoSeleccionado == 2) ? "No Derivado: " + ddlMotivoCancelacion.SelectedItem.Text : "Pendiente para enviar ";
                    else // Es derivacion automatica: Agrego los nuevos valores al resultadoCar
                    {  if (estadoSeleccionado == 2) resultadoDerivacion = resultadoCar + " - No Derivado:" + ddlMotivoCancelacion.SelectedItem.Text;
                        else resultadoDerivacion = resultadoCar + " - Pendiente para enviar";
                    }
                   
                }
                else//Se desasocia del lote y se setean a vacio los valores correspondientes
                {
                    //El unico estado para evaluar de la derivacion es estado=4 (Pendiente para enviar) los otros estados no desasocian lote
                    if (resultadoCar == "") resultadoDerivacion = "Pendiente de derivar";
                    else resultadoDerivacion = oDetalle.ResultadoCar.Replace(" - Pendiente para enviar", " - Pendiente de derivar");
                    estadoSeleccionado = 0;
                    observacion = string.Empty;
                    idLote = 0;
                    idUsuarioResultado = 0;
                    fechaDeHoyDetalle = DateTime.Parse("01/01/1900");
                    conResultado = false;
                }


                foreach (Business.Data.Laboratorio.Derivacion oDeriva in lista)
                {
                    //Cambia valores de la derivacion
                    #region Derivacion
                    oDeriva.Estado = estadoSeleccionado;
                    oDeriva.IdUsuarioRegistro = idUsuarioRegistro;
                    oDeriva.FechaRegistro = fechaDeHoy;
                    oDeriva.FechaResultado = DateTime.Parse("01/01/1900");
                    oDeriva.Idlote = idLote;
                    oDeriva.IdMotivoCancelacion = MotivoCancelacion;

                    //La observacion se cambia solo si es Alta, si se desasocia el lote, o si al modificar agrego una observacion
                    if (Request["Tipo"] == "Alta" || desasociaLote == 1 ||(Request["Tipo"] == "Modifica" && !string.IsNullOrEmpty(txtObservacion.Text)))
                    {
                            oDeriva.Observacion = observacion;
                    }

                    oDeriva.Save();
                    #endregion

                    //Cambia valores del detalle del protocolo
                    #region Detalle_Protocolo
                    oDetalle.ResultadoCar = resultadoDerivacion;
                    oDetalle.ConResultado = conResultado;
                    oDetalle.IdUsuarioResultado = idUsuarioResultado;
                    oDetalle.FechaResultado = fechaDeHoyDetalle;
                    oDetalle.Save();

                    #endregion

                    #region estado_protocolo
                    /*Actualiza estado de protocolo*/
                   /* if(oDetalle.IdProtocolo.Estado < 2)
                    {
                        if (oDetalle.IdProtocolo.ValidadoTotal("Derivacion", idUsuarioRegistro))
                            oDetalle.IdProtocolo.Estado = 2;  //validado total (cerrado);
                        else
                        {
                            if (oDetalle.IdProtocolo.EnProceso())
                            {
                                oDetalle.IdProtocolo.Estado = 1;//en proceso
                                // oProtocolo.ActualizarResultados(Request["Operacion"].ToString(), int.Parse(Session["idUsuario"].ToString()));
                            }
                            else
                                oDetalle.IdProtocolo.Estado = 0;
                        }
                        oDetalle.IdProtocolo.Save();
                    }

                    #endregion

                    #region Auditorias
                   
                    if (desasociaLote == 0)
                    {
                        //Auditoria: Para el alta
                        if (accion == "Alta" )
                        {
                            if(estadoSeleccionado == 2) //Se selecciono "No Enviado"
                            {
                                oDetalle.GrabarAuditoriaDetalleExtra("No Derivado", idUsuarioRegistro, "No Derivado: " + ddlMotivoCancelacion.SelectedItem.Text); //que se grabe el motivo de cancelacion
                            }
                            else //Se selecciono "Pendiente para enviar"
                            {
                                oDetalle.GrabarAuditoriaDetalleExtra(accion, idUsuarioRegistro, "Pendiente para enviar: Lote " + idLote);

                            }
                            continue;

                        }

                        //Auditoria:  Para la modificacion, si se selecciono "Pendiente para enviar", y antes tenian estado "Pendiente de derivar" o "No Enviado"
                        // Si ya tiene estado "Pendiente para derivar" no le hacemos auditoria
                        //int estado = Convert.ToInt32(((Label)(row.Cells[0].FindControl("lbl_estado"))).Text);
                        if (accion == "Modifica" && estadoSeleccionado == 4 && (estado == 0 || estado == 2))
                        {
                            oDetalle.GrabarAuditoriaDetalleExtra(accion, idUsuarioRegistro, "Pendiente para enviar: Lote " + idLote);
                        }
                    }
                    else
                    {
                        //Auditoria: Se destildo del lote
                        oDetalle.GrabarAuditoriaDetalleExtra("Elimina", idUsuarioRegistro, "Eliminado del lote");
                    }
                        
                  
                    #endregion
                }
            }
        }
*/
        private string LimpiarEstadoDerivacion(string resultadoCar)
        {
            if (string.IsNullOrEmpty(resultadoCar))
                 return "";

             string resultado = resultadoCar.Trim();

             string[] leyendas = {
                     " - No Derivado:",
                     " - Pendiente de derivar",
                     " - Pendiente para enviar",
                     " - Enviado",
                     " - No Enviado",
                     " - Recibido",
                     "No Derivado:",
                     "Pendiente de derivar",
                     "Pendiente para enviar",
                     "Enviado",
                     "No Enviado",
                     "Recibido"
                 };

             int posicion = resultado.Length;

             foreach (string leyenda in leyendas)
             {
                 int indice = resultado.IndexOf(leyenda,StringComparison.OrdinalIgnoreCase);

                 if (indice >= 0 && indice < posicion)
                     posicion = indice;
             }

             if (posicion < resultado.Length)
                 resultado = resultado.Substring(0, posicion).TrimEnd();

             return resultado;
        }

        protected void btnNoEnviado_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string listaIdDetalle = HFListaDetalles.Value;
                string idLote = (Request["idLote"] != null) ?  Request["idLote"].ToString() : "";
                string script = "NoEnviarDeterminaciones('" + listaIdDetalle + "','"+ idLote+"');";

                ScriptManager.RegisterStartupScript(
                    this,
                    this.GetType(),
                    "NoEnviarDeterminaciones",
                    script,
                    true);
            }
        }
        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarGrilla();
        }
        #endregion

        #region PDF
        //private void MostrarInforme()
        //{
        //    if (Session["idUsuario"] != null)
        //    {

        //        oUser = (Usuario)oUser.Get(typeof(Usuario), int.Parse(Session["idUsuario"].ToString()));
        //        oCon = (Configuracion)oCon.Get(typeof(Configuracion), "IdEfector", oUser.IdEfector);


        //        DataTable dt = GetDataSet(GenerarListaProtocolos(), "pdf");

        //        if (dt.Rows.Count > 0)
        //        {
        //            string informe = "../Informes/ControlDerivacion.rpt";

        //            ParameterDiscreteValue encabezado1 = new ParameterDiscreteValue();
        //            encabezado1.Value = oCon.EncabezadoLinea1;
        //            ParameterDiscreteValue encabezado2 = new ParameterDiscreteValue();
        //            encabezado2.Value = oCon.EncabezadoLinea2;
        //            ParameterDiscreteValue encabezado3 = new ParameterDiscreteValue();
        //            encabezado3.Value = oCon.EncabezadoLinea3;

        //            oCr.Report.FileName = informe;
        //            oCr.ReportDocument.SetDataSource(dt);
        //            oCr.ReportDocument.ParameterFields[0].CurrentValues.Add(encabezado1);
        //            oCr.ReportDocument.ParameterFields[1].CurrentValues.Add(encabezado2);
        //            oCr.ReportDocument.ParameterFields[2].CurrentValues.Add(encabezado3);
        //            oCr.DataBind();

        //            Utility oUtil = new Utility();
        //            string nombrePDF = oUtil.CompletarNombrePDF(oUser.IdEfector.IdEfector2.Trim() + "_Derivaciones");
        //            oCr.ReportDocument.ExportToHttpResponse(ExportFormatType.PortableDocFormat, Response, true, nombrePDF);
        //        }
        //    }
        //    else 
        //        Response.Redirect("../FinSesion.aspx", false);
        //}

        //protected void lnkPDF_Click(object sender, EventArgs e)
        //{
        //    if (Page.IsValid)
        //    {
        //        MostrarInforme();
        //    }

        //}
        private string GenerarListaProtocolos()
        {
            string m_lista = "";
            foreach (GridViewRow row in gvLista.Rows)
            {

                CheckBox a = ((CheckBox)(row.Cells[0].FindControl("CheckBox1")));
                if (a.Checked == true)
                {
                    if (m_lista == "")
                        m_lista += gvLista.DataKeys[row.RowIndex].Value.ToString();
                    else
                        m_lista += "," + gvLista.DataKeys[row.RowIndex].Value.ToString();
                }
            }
            return m_lista;
        }
        #endregion

        protected void btnAgregarDeterminaciones_Click(object sender, EventArgs e)
        {
            SetToken(); //actualizo los tokens cuando se vuelve del modal
            CargarGrilla();
        }
        /// 27.10.2026 pasamos las funciones js a aspx.cs

        protected void cvGeneral_ServerValidate(object source, ServerValidateEventArgs args)
        {
            //valida que selecciono un item
            args.IsValid = false;
            
            foreach (GridViewRow row in gvLista.Rows)
            {
                CheckBox chk = row.FindControl("CheckBox1") as CheckBox;
                if (chk != null && chk.Checked)
                {
                    args.IsValid = true;
                    break;
                }
            }
            cvGeneral.ErrorMessage = "*Seleccione una fila";

        }

        /// 27.10.2026 pasamos las funciones js a aspx.cs
        /// 3.12.2026 pasamos CheckBox1_CheckedChanged a gvLista_RowDataBound para evitar postback en Creacion

        //protected void ddlEstado_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (ddlEstado.SelectedValue == "2") //Si el estado es "No enviado" habilitar el ddl de motivos de cancelacion
        //    {
        //        ddlMotivoCancelacion.Enabled = true;
        //        rvMotivoCancelacion.Enabled = true;
        //    }
        //    else
        //    { 
        //        ddlMotivoCancelacion.Enabled = false;
        //        rvMotivoCancelacion.Enabled = false;
        //        ddlMotivoCancelacion.SelectedValue = "0";
        //    }
        //    rvMotivoCancelacion.UpdateAfterCallBack = true;
        //}

        /// 27.10.2026 pasamos las funciones js a aspx.cs

        //protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (Request["Tipo"] == "Modifica")
        //    {
        //        CheckBox chkStatus = (CheckBox)sender;
        //        if (!chkStatus.Checked) 
        //        {
        //            GridViewRow row = (GridViewRow)chkStatus.NamingContainer;
        //            int estado = Convert.ToInt32(((Label)(row.Cells[row.RowIndex].FindControl("lbl_estado"))).Text);
        //            if(estado  == 4)
        //            {
        //                string script = "  alert('Al desmarcar la determinacion se excluirá del lote.') ";

        //                ScriptManager.RegisterStartupScript(
        //                    this,
        //                    this.GetType(),
        //                    "aviso",
        //                    script,
        //                    true);
        //            }
        //        }

        //    }

        //}

        #region Validaciones

        protected void cvNoEnviado_ServerValidate(object source, ServerValidateEventArgs args)
        {
            //Determinaciones que no estan en un lote
            args.IsValid = false;
            HFListaDetalles.Value = "";
            foreach (GridViewRow row in gvLista.Rows)
            {
                CheckBox chk = row.FindControl("CheckBox1") as CheckBox;
                if (chk != null && chk.Checked)
                {
                    args.IsValid = true;
                    string idDetalle = gvLista.DataKeys[row.RowIndex].Value.ToString();
                    if (HFListaDetalles.Value == "")
                        HFListaDetalles.Value = idDetalle;
                    else
                        HFListaDetalles.Value = HFListaDetalles.Value + "|" + idDetalle;
                }
            }
            cvNoEnviado.ErrorMessage = "*Seleccione una fila";
        }

        protected void cvExcluir_ServerValidate(object source, ServerValidateEventArgs args)
        {
            //Determinaciones que que estan en un lote

            args.IsValid = false;
            HFListaDetalles.Value = "";
            int cantSeleccionados = 0;

            foreach (GridViewRow row in gvListaEdit.Rows)
            {
                CheckBox chk = row.FindControl("chkSel") as CheckBox;

                if (chk != null && chk.Checked)
                {
                    cantSeleccionados++;

                    string idDetalle = gvListaEdit.DataKeys[row.RowIndex].Value.ToString();

                    if (HFListaDetalles.Value == "")
                        HFListaDetalles.Value = idDetalle;
                    else
                        HFListaDetalles.Value += "|" + idDetalle;
                }
            }

            // Validacion para saber si selecciono filas
            if (cantSeleccionados == 0)
            {
                HFListaDetalles.Value = "";
                args.IsValid = false;
                cvExcluir.ErrorMessage = "*Seleccione una fila";
                return;
            }

            // Valida que el lote no quede vacio
            if (cantSeleccionados == gvListaEdit.Rows.Count)
            {
                HFListaDetalles.Value = "";
                args.IsValid = false;
                cvExcluir.ErrorMessage = "*El lote debe contener al menos una determinación. No puede quedar vacío";
                return;
            }

            args.IsValid = true;
        }
        #endregion

       
        protected void lnkMarcar_Click(object sender, EventArgs e)
        {
            MarcarSeleccionados(true);
        }

        protected void lnkDesMarcar_Click(object sender, EventArgs e)
        {
            MarcarSeleccionados(false);
        }
        private void MarcarSeleccionados(bool p)
        {
            if (Request["Tipo"] == "Alta")
            {
                foreach (GridViewRow row in gvLista.Rows)
                {
                    CheckBox a = ((CheckBox)(row.Cells[0].FindControl("CheckBox1")));
                    if (a.Checked == !p)
                        ((CheckBox)(row.Cells[0].FindControl("CheckBox1"))).Checked = p;
                }
            }
            else
            {
                foreach (GridViewRow row in gvListaEdit.Rows)
                {
                    CheckBox a = ((CheckBox)(row.Cells[0].FindControl("chkSel")));
                    if (a.Checked == !p)
                        ((CheckBox)(row.Cells[0].FindControl("chkSel"))).Checked = p;
                }
            }
        }
        
    }
}
