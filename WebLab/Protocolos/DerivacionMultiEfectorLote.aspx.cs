using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Business;
using System.Text;
using Business.Data.Laboratorio;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections;
using Business.Data;
using NHibernate;
using NHibernate.Expression;

namespace WebLab.Protocolos
{
    public partial class DerivacionMultiEfectorLote : System.Web.UI.Page
    {

        public Configuracion oC = new Configuracion();
        public Usuario oUser = new Usuario();

     
        protected void Page_PreInit(object sender, EventArgs e)
        {

            //MultiEfector: Filtra para configuracion del efector del usuario 
            if (Session["idUsuario"] != null)
            {
                oUser = (Usuario)oUser.Get(typeof(Usuario), int.Parse(Session["idUsuario"].ToString()));
                oC = (Configuracion)oC.Get(typeof(Configuracion), "IdEfector", oUser.IdEfector);
            }
            else
                Response.Redirect("../FinSesion.aspx", false);
        }
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {

                VerificaPermisos("Derivacion por Lotes");
                if (Request["idServicio"].ToString() != "5")
                    ProtocoloList1.CargarGrillaProtocolo(Request["idServicio"].ToString());
                else
                    pnlTitulo.Visible = false;

                if (Request["idLote"] != null)
                {
                    txtNumeroLote.Text = Convert.ToString(Request["idLote"]);
                    LoteDerivacion lote = new LoteDerivacion();
                    lote = (LoteDerivacion)lote.Get(typeof(LoteDerivacion), int.Parse(txtNumeroLote.Text));
                    CargarControladores(lote); //21/7/26 si viene por request es porque vuelve de "Recibir Lote" o de "Ingresar Protocolo" podemos cargar la grilla sin validar
                    //btnBuscar_Click(null, null); //21/7/26 genera error por Page.isValid
                }
                txtNumeroLote.Focus();

            }
        }
        private void VerificaPermisos(string sObjeto)
        {
            if (Session["idUsuario"] != null)
            {
                if (Session["s_permiso"] != null)
                {
                    Utility oUtil = new Utility();
                    int i_permiso = oUtil.VerificaPermisos((ArrayList)Session["s_permiso"], sObjeto);
                    switch (i_permiso)
                    {
                        case 0:
                            Response.Redirect("../AccesoDenegado.aspx", false);
                            break;
                        case 1:
                            Response.Redirect("../AccesoDenegado.aspx", false);
                            break;
                    }
                }
                else
                    Response.Redirect("../FinSesion.aspx", false);
            }
            else
                Response.Redirect("../FinSesion.aspx", false);
        }
        private void resetearForm()
        {
            gvProtocolosDerivados.DataSource = null;
            gvProtocolosDerivados.EmptyDataText = "";
            gvProtocolosDerivados.DataBind();
            divControlLote.Attributes["class"] = "form-group";
            lblErrorEfectorOrigen.Visible = false;
            lblCantidadRegistros.Text = "";
            lblEstadoLote.Text = "";
            btnRecibirLote.Enabled = false;
            lblEfectorOrigen.Text = "";
            divScroll.Style["height"] = "auto";
        }
        protected bool NoIngresado(int estado)
        {
            bool tiene = true;

            switch (estado)
            {
                case 1:
                    tiene = true;
                    break;
                case 2:
                    tiene = false;
                    break;
                case 3:
                    tiene = true;
                    break;
            }
            return tiene;
        } 
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                resetearForm();
                LoteDerivacion lote = new LoteDerivacion();
                lote = (LoteDerivacion)lote.GetIfExists(typeof(LoteDerivacion), int.Parse(txtNumeroLote.Text));

                if (lote != null)
                {
                    if (lote.Baja) //4.12.2026 para lotes eliminados mostramos otro mensaje de error
                    {
                        cvGeneral.IsValid = false;
                        cvGeneral.ErrorMessage = "Número de lote invalido ";
                        return;
                    }
                    if (efectorCorrecto(lote))
                    { //El efector destino es el efector logueado
                        CargarControladores(lote);
                    }

                }
                else
                {
                    //ScriptManager.RegisterStartupScript(this, GetType(), "mensajeError", "alert('Número de lote inexistente.');", true);
                    cvGeneral.IsValid = false;
                    cvGeneral.ErrorMessage = "Número de lote inexistente.";
                    return;
                }
            }
        }

        
        private void CargarControladores(LoteDerivacion lote)
        {
            //Si el lote es Derivado se habilita el botón para recibirlo
            if (lote.Estado == 2)
            {
                btnRecibirLote.Enabled = true;
            }

            //Cargo el estado 
            //   lblEstadoLote.Text = lote.descripcionEstadoLote();

            LoteDerivacionEstado estado = new LoteDerivacionEstado();
            estado = (LoteDerivacionEstado)estado.Get(typeof(LoteDerivacionEstado), lote.Estado);
            lblEstadoLote.Text = estado.Nombre;

            //Cargo el efector de Origen
            if (lote.IdEfectorOrigen != null)  
                    lblEfectorOrigen.Text = lote.IdEfectorOrigen.Nombre;
               
                //Cargo grilla de protocolos para ingresar
                DataTable dt = LeerDatosProtocolosDerivados();
                if (dt != null)
                {
                    gvProtocolosDerivados.DataSource = dt;
                    gvProtocolosDerivados.DataBind();

                }


            int cantidad = dt.Rows.Count;
            if (cantidad > 0)
            {               
                lblCantidadRegistros.Text = "Cantidad de registros encontrados " + cantidad;

                if (cantidad <= 10)
                    divScroll.Style["height"] = "auto";  // altura mínima 
                else
                    divScroll.Style["height"] = "500px";  // altura grande con scroll

            }
            else
            {                             

                //Si no trajo datos verifico el estado del lote
          //      gvProtocolosDerivados.EmptyDataRowStyle.ForeColor = System.Drawing.Color.Red;
                switch (lote.Estado)
                {
                    case 1:
                        // gvProtocolosDerivados.EmptyDataText = "No se puede recepcionar lote, todavia no se ha derivado."; break;
                        lblCantidadRegistros.Text = "No se puede recepcionar lote, todavia no se ha derivado "; break;
                    case 2:
                    case 3:
                    case 4:
                    case 5:                        
                        lblCantidadRegistros.Text = "No se encontraron protocolos para el lote ingresado.";  break;
                    
                            case 6:  //Si esta el lote esta completo muestro otro mensaje de la grilla                        
                        lblCantidadRegistros.Text = "Ya se ingresaron todos los protocolos del lote."; break;
                        
                        
                        }
                        divScroll.Style["height"] = "auto";
                 }                                                   
                
        }

        private bool efectorCorrecto(LoteDerivacion lote)
        {
            
                //Verifico que el efector de Destino sea el que se tenga que ingresar
                if (lote.IdEfectorDestino.IdEfector == oUser.IdEfector.IdEfector)
                {
                    gvProtocolosDerivados.Visible = true;
                    return true;
                }
                else
                {
                    //Efector e = new Efector();
                    //e = (Efector)e.Get(typeof(Efector), lote.IdEfectorDestino.IdEfector);

                    lblErrorEfectorOrigen.Visible = true;
                    lblErrorEfectorOrigen.Text = "El lote no corresponde al efector del usuario '" + oC.IdEfector.Nombre + "'";
                    divControlLote.Attributes["class"] = "form-group has-error";
                    gvProtocolosDerivados.Visible = false; //para que no salga el cartel de grilla vacia
                    return false;
                }


        }



        private DataTable LeerDatosProtocolosDerivados()
        {

            string m_strSQL =
                @"select convert(varchar(10),P.fecha,103) as fecha, P.numero, P.idPaciente  as idPaciente, DE.descripcion as EstadoDerivacion , 
                P.idProtocolo , L.idEfectorDestino , ef.nombre ,
                case when P.idPaciente > 0 then
				 Pa.nombre + ' ' + Pa.apellido 
				 else M.nombre+' - '+ P.descripcionProducto end as paciente
                from LAB_Derivacion D
                    inner join LAB_DetalleProtocolo as Det with (nolock) on Det.idDetalleProtocolo = D.idDetalleProtocolo
                    inner join LAB_Protocolo as P with (nolock) on P.idProtocolo = det.idProtocolo
                    inner join LAB_DerivacionEstado as DE with (nolock) on DE.idEstado = D.estado
                    inner join LAB_LoteDerivacion L with (nolock) on L.idLoteDerivacion = D.idLote
                    inner join Sys_Efector ef with (nolock) on ef.idEfector = l.idEfectorDestino
                    inner join Sys_Paciente Pa with (nolock) on Pa.idPaciente = P.idPaciente
                    left join LAB_Muestra AS M with (nolock) ON P.idMuestra = M.idMuestra AND M.baja = 0
                where P.baja = 0
                    and L.estado in (2, 4, 5)
                    and D.estado=1
                    and D.idLote = " + txtNumeroLote.Text + @" 
                group by P.fecha, P.numero, P.idPaciente, DE.descripcion,  P.idProtocolo ,
                L.idEfectorDestino , ef.nombre ,  Pa.nombre + ' ' + Pa.apellido ,P.descripcionProducto,M.nombre
                ORDER BY numero";


            DataSet Ds = new DataSet();
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SIL_ReadOnly"].ConnectionString); ///Performance: conexion de solo lectura
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(m_strSQL, conn);
            

            adapter.Fill(Ds);
            return Ds.Tables[0];
        }


        //protected bool HabilitarIngreso()
        //{
        //    bool puedeIngresarProtocolo = false;

        //    LoteDerivacion lote = new LoteDerivacion();
        //    lote = (LoteDerivacion)lote.Get(typeof(LoteDerivacion), Convert.ToInt32(txtNumeroLote.Text));

        //    /* Estados del Lote
        //     idEstado	nombre
        //            1	Creado -> NO permitir cargar protocolo
        //            2	Derivado -> NO permitir cargar protocolo
        //            3	Cancelado -> NO permitir cargar protocolo
        //            4	Recibido ->  permitir cargar protocolo
        //            5	Ingresado ->  permitir cargar protocolo
        //            6	Completado ->  No hay más protocolos para cargar
             
        //     */
        //    if (lote.Estado == 5 || lote.Estado == 4)
        //    {
        //        puedeIngresarProtocolo = true;
        //    }
        //    return puedeIngresarProtocolo;
        //}

        #region NuevoLote

        /*
        protected void lnkIngresoProtocolo_Command(object sender, CommandEventArgs e)
        {
            int idProtocolo = Convert.ToInt32(e.CommandArgument);
            int idPaciente = Convert.ToInt32(e.CommandName);
            GenerarNuevoProtocolo(idProtocolo, idPaciente);
        }
        private void GenerarNuevoProtocolo(int idProtocoloOrigen, int idPaciente)
        {

            string  s_idServicio, idLote;

            Protocolo p = new Protocolo();
            p = (Protocolo)p.Get(typeof(Protocolo), idProtocoloOrigen);

            s_idServicio = p.IdTipoServicio.IdTipoServicio.ToString();
            idLote = txtNumeroLote.Text;
           
            if(idPaciente > 0)
            {
                Response.Redirect("ProtocoloEdit2.aspx?idEfectorSolicitante=" + p.IdEfector.IdEfector +
                    "&idProtocolo=" + idProtocoloOrigen +
                    "&idServicio=" + s_idServicio +
                    "&idLote=" + idLote +
                    "&idPaciente=" + idPaciente +
                     "&Operacion=AltaDerivacionMultiEfectorLote", false);
            }
            else
            {
                //Es Muestra No Pacientes
                Response.Redirect("ProtocoloProductoEdit.aspx?idEfectorSolicitante=" + p.IdEfector.IdEfector +
                   "&idProtocolo=" + idProtocoloOrigen +
                   "&idServicio=" + s_idServicio +
                   "&idLote=" + idLote +
                   "&Desde=AltaDerivacionMultiEfectorLote" +
                   "&Operacion=AltaDerivacionMultiEfectorLote" , false);
            }
           
        }
        */

        private void GenerarNuevoProtocolo(object idProtocoloOrigen )
        {

            string s_idServicio, idLote;
            int i_idProtocoloOrigen = int.Parse(idProtocoloOrigen.ToString());

            Protocolo p = new Protocolo();
            p = (Protocolo)p.Get(typeof(Protocolo), i_idProtocoloOrigen);

            s_idServicio = p.IdTipoServicio.IdTipoServicio.ToString();
            idLote = txtNumeroLote.Text;
            int idPaciente= p.IdPaciente.IdPaciente;

            if (p.IdPaciente.IdPaciente > 0)
            {
                Response.Redirect("ProtocoloEdit2.aspx?idEfectorSolicitante=" + p.IdEfector.IdEfector +
                    "&idProtocolo=" + idProtocoloOrigen +
                    "&idServicio=" + s_idServicio +
                    "&idLote=" + idLote +
                    "&idPaciente=" + idPaciente +
                     "&Operacion=AltaDerivacionMultiEfectorLote", false);
            }
            else
            {
                //Es Muestra No Pacientes
                Response.Redirect("ProtocoloProductoEdit.aspx?idEfectorSolicitante=" + p.IdEfector.IdEfector +
                   "&idProtocolo=" + idProtocoloOrigen +
                   "&idServicio=" + s_idServicio +
                   "&idLote=" + idLote +
                   "&Desde=AltaDerivacionMultiEfectorLote" +
                   "&Operacion=AltaDerivacionMultiEfectorLote", false);
            }

        }

        #endregion

        #region RecibirLote
        protected void btn_recibirLote_Click(object sender, EventArgs e)
        {
            Response.Redirect("DerivacionRecibirLote.aspx?idLote=" + txtNumeroLote.Text + "&idServicio=" + Request["idServicio"], false);
        }


        #endregion

        protected void gvProtocolosDerivados_RowDataBound(object sender, GridViewRowEventArgs e)
        {          
             
            ///Cuando se carga la grilla es porque ya verifiqué el estado del lote

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton cmdProtocolo = (LinkButton)e.Row.Cells[3].Controls[1];
                cmdProtocolo.CommandArgument = this.gvProtocolosDerivados.DataKeys[e.Row.RowIndex].Value.ToString();
                cmdProtocolo.ToolTip = "Ingresar Protocolo";
                    if ((lblEstadoLote.Text == "Recibido") || (lblEstadoLote.Text == "Ingresado Parcial"))
                        cmdProtocolo.Enabled = true;
                    else

                        cmdProtocolo.Enabled = false;
                }

            
        }

        protected void gvProtocolosDerivados_RowCommand(object sender, GridViewCommandEventArgs e)
        {
           
                     
            GenerarNuevoProtocolo (e.CommandArgument);
        }

        protected void cvGeneral_ServerValidate(object source, ServerValidateEventArgs args)
        {
            int salida = 0;
            resetearForm();
            if (string.IsNullOrEmpty(txtNumeroLote.Text))
            {
                args.IsValid = false;
                cvGeneral.ErrorMessage = "*";
                return;
            }
            if (!int.TryParse(txtNumeroLote.Text, out salida))
            {
                args.IsValid = false;
                cvGeneral.ErrorMessage = "El numero de lote ingresado no es valido.";
                return;
            }
            
        }
    }
}