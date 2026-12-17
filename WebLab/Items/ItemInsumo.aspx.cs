using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Text;
using Business.Data.AutoAnalizador;
using System.Data;
using System.Data.SqlClient;
using Business;
using NHibernate;
using NHibernate.Expression;
using System.Collections;
using Business.Data.Laboratorio;
using Business.Data;
using System.Text.RegularExpressions;
using System.Configuration;
using System.Drawing;
using NHibernate.SqlCommand;

namespace WebLab.Items
{
    public partial class ItemInsumo : System.Web.UI.Page
    {
        //   private int cantidad = 0;
        // public string mensagitoInicial = ""; string mensagitoProcesa = "";

        public Usuario oUser = new Usuario();
       
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Session["idUsuario"]!= null)
                oUser = (Usuario)oUser.Get(typeof(Usuario), int.Parse(Session["idUsuario"].ToString()));
            else
                Response.Redirect("../FinSesion.aspx", false);


        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                VerificaPermisos("Auditoria de Insumo");


                CargarListas();
            }

        }
        protected void cvValidacionInput_ServerValidate(object source, ServerValidateEventArgs args)
        {




            if (txtFechaDesde.Value != "")

            {
                if (DateTime.Parse(txtFechaDesde.Value) > DateTime.Now)
                {
                    //TxtDatos.Value = "";
                    args.IsValid = false;
                    this.cvValidacionInput.ErrorMessage = "La Fecha Desde no puede ser superior a la fecha actual";
                    return;
                }
                else
                {
                    //if (DateTime.Parse(txtFechaHasta.Value) < DateTime.Parse(txtFechaDesde.Value))
                    //{
                    //    //TxtDatos.Value = "";
                    //    args.IsValid = false;
                    //    this.cvValidacionInput.ErrorMessage = "La Fecha desde no puede ser mayor a fecha hasta";
                    //    return;
                    //}
                    //else
                    args.IsValid = true;
                }
            }
            else args.IsValid = false;



            //if (txtFechaHasta.Value != "")

            //{
            //    if (DateTime.Parse(txtFechaHasta.Value) > DateTime.Now)
            //    {
            //        //TxtDatos.Value = "";
            //        args.IsValid = false;
            //        this.cvValidacionInput.ErrorMessage = "La Fecha Hasta no puede ser superior a la fecha actual";
            //        return;
            //    }
            //    else
            //    {
            //        if (DateTime.Parse(txtFechaHasta.Value) < DateTime.Parse(txtFechaDesde.Value))
            //        {
            //            //TxtDatos.Value = "";
            //            args.IsValid = false;
            //            this.cvValidacionInput.ErrorMessage = "La Fecha desde no puede ser mayor a fecha hasta";
            //            return;
            //        }
            //        else
            //            args.IsValid = true;

            //    }
            //}
            //else
            //    args.IsValid = false;

        }

        private void CargarListas()
        {
            string connReady = ConfigurationManager.ConnectionStrings["SIL_ReadOnly"].ConnectionString; ///Performance: conexion de solo lectura


            Utility oUtil = new Utility();
            ///Carga de combos de servicios
            ///
            string m_ssql = "select idTipoServicio, nombre from Lab_TipoServicio (nolock) WHERE idTipoServicio<>5 and (baja = 0)";
            oUtil.CargarCombo(ddlServicio, m_ssql, "idTipoServicio", "nombre", connReady);
            ddlServicio.Items.Insert(0, new ListItem("Todos", "0"));
            CargarArea();


            if (oUser.IdEfector.IdEfector.ToString() == "227")
            {
                m_ssql = "select distinct E.idEfector, E.nombre  from sys_efector E (nolock) " +
                     " INNER JOIN lab_Configuracion C (nolock)  on C.idEfector=E.idEfector " +
                     "order by E.nombre";

                oUtil.CargarCombo(ddlEfector, m_ssql, "idEfector", "nombre", connReady);
                //  ddlEfector.Items.Insert(0, new ListItem("Seleccione Efector", "0"));
            }
            else
            {
                m_ssql = "select  E.idEfector, E.nombre  from sys_efector E (nolock)   where E.idEfector= " + oUser.IdEfector.IdEfector.ToString();
                oUtil.CargarCombo(ddlEfector, m_ssql, "idEfector", "nombre", connReady);
            }
           //Inicio con la busqueda inhabilitada, la habilito cuando elija el area
            ddlItem.Enabled = false;
            txtCodigo.Enabled = false;
        }

        private void CargarArea()
        {
            string connReady = ConfigurationManager.ConnectionStrings["SIL_ReadOnly"].ConnectionString; ///Performance: conexion de solo lectura

            Utility oUtil = new Utility();
            string m_ssql = "";
            if (ddlServicio.SelectedValue != "0")
                m_ssql = "select idArea, nombre from Lab_Area (nolock) where baja=0  and idTipoServicio=" + ddlServicio.SelectedValue + " order by nombre";
            else
                m_ssql = "select idArea, nombre from Lab_Area (nolock)  where baja=0  order by nombre";
            oUtil.CargarCombo(ddlArea, m_ssql, "idArea", "nombre", connReady);
            ddlArea.Items.Insert(0, new ListItem("Todas", "0"));
            ddlArea.UpdateAfterCallBack = true;

        }
        private void VerificaPermisos(string sObjeto)
        {
            if (Session["s_permiso"] != null)
            {
                Utility oUtil = new Utility();
                int i_permiso = oUtil.VerificaPermisos((ArrayList)Session["s_permiso"], sObjeto);
                switch (i_permiso)
                {
                    case 0: Response.Redirect("../AccesoDenegado.aspx", false); break;
                    case 1: Response.Redirect("../AccesoDenegado.aspx", false); break;
                }
            }
            else Response.Redirect("../FinSesion.aspx", false);
        }

        private void CargarGrilla()
        {

            gvLista.DataSource = LeerDatos();
            gvLista.DataBind();
            //    PonerImagenes();

            //PintarReferencias();
        }


        private DataTable LeerDatos()
        {
            string m_condicion = "";

            if (ddlArea.SelectedValue != "0") m_condicion += " and I.idArea=" + ddlArea.SelectedValue;

            m_condicion += " and Ie.idEfector=" + ddlEfector.SelectedValue;

            if (ddlEstado.SelectedValue != "T")
            {
                if (ddlEstado.SelectedValue == "D")
                    m_condicion += " and Ie.sininsumo=0";
                if (ddlEstado.SelectedValue == "S")
                    m_condicion += " and Ie.sininsumo=1";
            }

            if(ddlItem.SelectedValue != "0" && ddlItem.SelectedValue != "")  m_condicion += " and I.idItem=" + ddlItem.SelectedValue;





            string m_strSQL = @" select ie.iditemefector, I.codigo, I.nombre, case when sininsumo=0 then 'Disponible' else 'Sin Insumo' end as estado, sininsumo
		from lab_itemefector IE (nolock) 
		inner join lab_item I (nolock)  on IE.iditem= I.iditem
		where 	Ie.disponible=1
        and Ie.idefector=Ie.idefectorderivacion
		and I.baja=0   " + m_condicion + " order by I.codigo ";


            DataSet Ds = new DataSet();
            SqlConnection conn = (SqlConnection)NHibernateHttpModule.CurrentSession.Connection;
            //SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SIL_ReadOnly"].ConnectionString); ///Performance: conexion de solo lectura
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(m_strSQL, conn);
            adapter.Fill(Ds);

            // 
            lblCantidadRegistros.Text = Ds.Tables[0].Rows.Count.ToString() + " determinaciones encontrados";


            return Ds.Tables[0];
        }

        protected void ddlServicio_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarArea();

            //Blanquelo datos de busqueda de ITEM
            ddlItem.Enabled = false;
            ddlItem.Items.Clear();
            txtCodigo.Enabled = false;
            txtCodigo.Text = string.Empty;

        }

        protected void lnkMarcar_Click(object sender, EventArgs e)
        {
            MarcarSeleccionados(true);
            //PintarReferencias();
        }
        private void PintarReferencias()
        {
            int celda = 4;
            foreach (GridViewRow row in gvLista.Rows)
            {
                switch (row.Cells[celda].Text)
                {
                    case "True": //sin insumo
                        { 
                            for (int i = 0;  i < gvLista.Columns.Count; i++)
                            { row.Cells[i].BackColor = Color.LightPink;
                            }

                            System.Web.UI.WebControls.Image hlnk = new System.Web.UI.WebControls.Image();
                            hlnk.ImageUrl = "../App_Themes/default/images/rojo.gif";
                            hlnk.ToolTip = "Sin insumo";
                            row.Cells[celda].Controls.Add(hlnk);
                        }
                        break;
                    case "False": //disponible
                        {
                            System.Web.UI.WebControls.Image hlnk = new System.Web.UI.WebControls.Image();
                            hlnk.ImageUrl = "../App_Themes/default/images/verde.gif";
                            hlnk.ToolTip = "Disponible";
                            row.Cells[celda].Controls.Add(hlnk);
                        }
                        break;

                }
            }
        }
        protected void lnkDesmarcar_Click(object sender, EventArgs e)
        {
            MarcarSeleccionados(false);
            //PintarReferencias();
        }

        private void MarcarSeleccionados(bool p)
        {
            foreach (GridViewRow row in gvLista.Rows)
            {
                CheckBox a = ((CheckBox)(row.Cells[0].FindControl("CheckBox1")));
                if (a.Checked == !p)
                    ((CheckBox)(row.Cells[0].FindControl("CheckBox1"))).Checked = p;
            }
        }


        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            Guardar();
            CargarGrilla();

        }

        private void Guardar()
        {
            if (Page.IsValid)
            {
                foreach (GridViewRow row in gvLista.Rows)
                {
                    CheckBox a = ((CheckBox)(row.Cells[0].FindControl("CheckBox1")));
                    if (a.Checked == true)
                    {

                        ItemEfector oItem = new ItemEfector();
                        oItem = (ItemEfector)oItem.Get(typeof(ItemEfector), int.Parse(gvLista.DataKeys[row.RowIndex].Value.ToString()));


                        if (oItem != null)
                        {
                            if (oItem.SinInsumo)
                            {
                                oItem.SinInsumo = false;
                                oItem.IdUsuarioRegistro = oUser;
                                oItem.FechaRegistro = DateTime.Now;
                                oItem.Save();

                                oItem.IdItem.GrabarAuditoriaDetalleItem("Cambia estado", oUser, "Disponible", oUser.IdEfector.Nombre, "");

                                ActualizarProtocolos(oItem.IdItem, "0", oUser);
                            }
                            else
                            {
                                oItem.SinInsumo = true;
                                oItem.IdUsuarioRegistro = oUser;
                                oItem.FechaRegistro = DateTime.Now;
                                oItem.Save();
                                oItem.IdItem.GrabarAuditoriaDetalleItem("Cambia estado", oUser, "Sin Insumo", oUser.IdEfector.Nombre, "");

                                ActualizarProtocolos(oItem.IdItem, "1", oUser);
                            }
                            //ISession m_session = NHibernateHttpModule.CurrentSession;
                            //ICriteria crit = m_session.CreateCriteria(typeof(ItemEfector));
                            //crit.Add(Expression.Eq("IdEfector", oUser.IdEfector));
                            //crit.Add(Expression.Eq("IdItem", oItem.IdItem));
                            //IList items = crit.List();
                            //foreach (ItemEfector oResultado in items)
                            //{
                            //    if (oResultado.SinInsumo)
                            //    {
                            //        oResultado.SinInsumo = false;
                            //        oResultado.IdUsuarioRegistro = oUser;
                            //        oResultado.FechaRegistro = DateTime.Now;
                            //        oResultado.Save();

                            //        oItem.IdItem.GrabarAuditoriaDetalleItem("Cambia estado", oUser, "Disponible", oUser.IdEfector.Nombre, "");

                            //        ActualizarProtocolos(oItem.IdItem, "0", oUser);
                            //    }
                            //    else
                            //    {
                            //        oResultado.SinInsumo = true;
                            //        oResultado.IdUsuarioRegistro = oUser;
                            //        oResultado.FechaRegistro = DateTime.Now;
                            //        oResultado.Save();
                            //        oItem.IdItem.GrabarAuditoriaDetalleItem("Cambia estado", oUser, "Sin Insumo", oUser.IdEfector.Nombre, "");

                            //        ActualizarProtocolos(oItem.IdItem, "1", oUser);
                            //    }

                            //} // foreach


                        }
                    }// chececk
                }// primero    
            }
        }

        private void ActualizarProtocolos(Item  oItem, string s_tipo, Usuario oUser)
        {
            string str_condicion = "";
            string m_strSQL = @" 	select DP.iddetalleprotocolo
	from lab_detalleprotocolo DP (nolock)
	inner join       LAb_Protocolo P (nolock) on DP.idprotocolo=p.idprotocolo
                where P.baja=0 
                and P.estado<2 
                and P.IdEfector=" + oUser.IdEfector.IdEfector.ToString() + @" 
                and DP.idsubitem=" + oItem.IdItem.ToString() ;
            if (txtFechaDesde.Value != "")
            {
                DateTime fecha1 = DateTime.Parse(txtFechaDesde.Value);
                str_condicion += " AND P.fecha>= '" + fecha1.ToString("yyyyMMdd") + "'";
            }
            //if (txtFechaHasta.Value != "")
            //{
            //    DateTime fecha2 = DateTime.Parse(txtFechaHasta.Value);
            //    str_condicion += " AND P.fecha<= '" + fecha2.ToString("yyyyMMdd") + "'";
            //}

            if (s_tipo=="1")  // poner marca sin insumo solo trae los anteriores a tres dias y sin validar
                str_condicion += @"  	and DP.idusuariovalida=0	   ";
            //if (s_tipo == "0")  // poner marca disponible es sacar la marca de validado lo de estaba a partir de hoy. 
            //    str_condicion += @"  	and DP.idusuariovalida>0	   ";

            m_strSQL += str_condicion;

            DataSet Ds = new DataSet();
            SqlConnection conn = (SqlConnection)NHibernateHttpModule.CurrentSession.Connection;
            //    SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SIL_ReadOnly"].ConnectionString); ///Performance: conexion de solo lectura
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(m_strSQL, conn);
            adapter.Fill(Ds);

            // 
            for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
            {
                DetalleProtocolo detalle = new DetalleProtocolo();
                detalle = (DetalleProtocolo)detalle.Get(typeof(DetalleProtocolo), int.Parse(Ds.Tables[0].Rows[i][0].ToString()));
                if (detalle != null)
                {
                    if (s_tipo == "1")
                        detalle.GuardarSinInsumo(oUser);
                    if (s_tipo == "0")
                        detalle.GuardarDisponible();
                    ActualizaEstadoProtocolo(detalle.IdProtocolo);
                }
            }

        }

        private void ActualizaEstadoProtocolo(Protocolo oRegistro)
        {
            if (oRegistro.ValidadoTotal("Valida", int.Parse(oUser.IdUsuario.ToString())))
            {
                if (oRegistro.Estado < 2) oRegistro.FechaFinalizacion = DateTime.Now;//solo actualiza la fecha de finalizacion si no estaba terminado antes

                oRegistro.Estado = 2;  //validado total (cerrado);
                                       //oProtocolo.ActualizarResultados(Request["Operacion"].ToString(), int.Parse(Session["idUsuario"].ToString()));
                if (!oRegistro.Notificarresultado) // no se notifica a sips
                    oRegistro.Estado = 3; ///Accceso Restringido;
            }
            else
            {
                if (oRegistro.EnProceso())
                {
                    oRegistro.Estado = 1;//en proceso
                                         // oProtocolo.ActualizarResultados(Request["Operacion"].ToString(), int.Parse(Session["idUsuario"].ToString()));
                }
                else
                    oRegistro.Estado = 0;

            }


            oRegistro.Save();
        }

        protected void ddlArea_SelectedIndexChanged(object sender, EventArgs e)
        {

            //Actualizo items
            CargarItem();
            CargarGrilla();
        }

        protected void ddlEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if(ddlItem.Enabled)//17.12.2026 Los analisis que se muestran tienen que respetar el filtro de estado
                CargarItem(); 
            CargarGrilla();
        }

        private void CargarItem()
        {
            if (Session["idUsuario"].ToString() != null)
            {
                Usuario oUser = new Usuario();
                oUser = (Usuario)oUser.Get(typeof(Usuario), int.Parse(Session["idUsuario"].ToString()));

                Utility oUtil = new Utility();
                string condicion = "";

                if (ddlArea.SelectedValue != "0")
                    condicion = " and I.idArea=" + ddlArea.SelectedValue;
                
                //17.12.2026 contemplamos tambien el filtro estado
                if (ddlEstado.SelectedValue != "T")
                {
                    if (ddlEstado.SelectedValue == "D")
                        condicion += " and Ie.sininsumo=0";
                    if (ddlEstado.SelectedValue == "S")
                        condicion += " and Ie.sininsumo=1";
                }

                string m_ssql = @" select I.idItem, I.nombre + ' (' + I.codigo + ')' as nombre from Lab_Item as I  (nolock) 
                                   inner join lab_itemEfector as IE on IE.idItem= I.idItem and IE.idEfector= " + oUser.IdEfector.IdEfector.ToString() +
                               @" where I.baja=0  AND IE.idEfector=Ie.idEfectorDerivacion " + condicion +  " order by I.nombre";
                oUtil.CargarCombo(ddlItem, m_ssql, "idItem", "nombre");
                ddlItem.Items.Insert(0, new ListItem("Todos", "0"));
                ddlItem.UpdateAfterCallBack = true;

                //16.12.2026 Habilitamos busqueda por ITEM
                ddlItem.Enabled = true;
                txtCodigo.Enabled = true;
            }
            else Response.Redirect("../FinSesion.aspx", false);
        }
        /// 13.10.2026 Filtrado por Analisis
        // Se utiliza un método común de búsqueda para permitir buscar el código ingresado
        // tanto cuando cambia el texto como al presionar Enter, incluso si el código
        // es el mismo que ya estaba ingresado.
        protected void btnBuscarCodigo_Click(object sender, EventArgs e)
        {
            BuscarItemPorCodigo();
        }
        protected void txtCodigo_TextChanged(object sender, EventArgs e) 
        {
            BuscarItemPorCodigo();
        }
        private void BuscarItemPorCodigo()
        {
            if (txtCodigo.Text != "") 
            {
                Item oItem = new Item();
                Area oArea = new Area();
                cvCodigo.IsValid = true;
                ISession m_session = NHibernateHttpModule.CurrentSession;
                ICriteria crit = m_session.CreateCriteria(typeof(Item));
                crit.Add(Expression.Eq("Codigo", txtCodigo.Text));
                crit.Add(Expression.Eq("Baja", false));
                if (ddlArea.SelectedValue != "0")
                    crit.Add(Expression.Eq("IdArea", (Area)oArea.Get(typeof(Area), int.Parse(ddlArea.SelectedValue))));

                if (ddlEstado.SelectedValue != "T")
                {
                    string ssql = " {alias}.idItem in (SELECT IE.idItem FROM LAB_ItemEfector IE " +
                                  " WHERE IE.idEfector = " + oUser.IdEfector.IdEfector +
                                  " AND IE.idEfector = IE.idEfectorDerivacion ";

                    if (ddlEstado.SelectedValue == "D")
                        ssql += " AND IE.sininsumo = 0";

                    if (ddlEstado.SelectedValue == "S")
                        ssql += " AND IE.sininsumo = 1";

                    ssql += ")";

                    crit.Add(Expression.Sql(ssql));
                }

                oItem = (Item)crit.UniqueResult();
                if (oItem != null)
                {
                    ddlItem.SelectedValue = oItem.IdItem.ToString();
                }
                else
                {
                    //17.12.2026 Cambio label lblMensaje por custom validator
                    cvCodigo.ErrorMessage = "El codigo " + txtCodigo.Text.ToUpper() + " no existe.";
                    cvCodigo.IsValid = false;
                    ddlItem.SelectedValue = "0";
                    txtCodigo.Text = "";
                    txtCodigo.UpdateAfterCallBack = true;
                }
            }
            else
                ddlItem.SelectedValue = "0";

            txtCodigo.UpdateAfterCallBack = true;
            ddlItem.UpdateAfterCallBack = true;

            CargarGrilla();
        }

        protected void ddlItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarGrilla();
        }

        protected void gvLista_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int celda = 4;

                switch (e.Row.Cells[celda].Text)
                {
                    case "True":
                        for (int i = 0; i < gvLista.Columns.Count; i++)
                            e.Row.Cells[i].BackColor = Color.LightPink;

                        System.Web.UI.WebControls.Image imgRojo = new System.Web.UI.WebControls.Image();
                        imgRojo.ImageUrl = "../App_Themes/default/images/rojo.gif";
                        imgRojo.ToolTip = "Sin insumo";
                        e.Row.Cells[celda].Controls.Add(imgRojo);
                        break;

                    case "False":
                        System.Web.UI.WebControls.Image imgVerde = new System.Web.UI.WebControls.Image();
                        imgVerde.ImageUrl = "../App_Themes/default/images/verde.gif";
                        imgVerde.ToolTip = "Disponible";
                        e.Row.Cells[celda].Controls.Add(imgVerde);
                        break;
                }
            }
        }
    }
}