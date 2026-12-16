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
using Business;
using Business.Data.Laboratorio;
using CrystalDecisions.Shared;
using System.IO;
using System.Data.SqlClient;
using CrystalDecisions.Web;
using Business.Data;

namespace WebLab.Derivaciones
{
    public partial class Derivados2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Session["idUsuario"] != null)
                {
                    if (Request["tipo"] == "informe")
                    {
                        lblTitulo.Text = "NUEVO LOTE";
                        VerificaPermisos("Crear Lote");
                    }
                    if (Request["tipo"] == "resultado")
                    {
                        lblTitulo.Text = "CARGA DE RESULTADOS DE DERIVACIONES";
                        VerificaPermisos("Resultados");
                        //Para los resultados debe estar el estado "Enviado" en la grilla
                    }
                    CargarListas();

                    txtFechaDesde.Value = DateTime.Now.ToShortDateString();
                    txtFechaHasta.Value = DateTime.Now.ToShortDateString();
                    txtFechaDesde.Focus();
                }
                else
                    Response.Redirect("../FinSesion.aspx", false);
            }
        }

        private void VerificaPermisos(string sObjeto)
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
                        //case 1: btn .Visible = false; break;
                }
            }
            else
                Response.Redirect("../FinSesion.aspx", false);
        }

        private void CargarListas()
        {
            Usuario oUser = new Usuario();
            oUser = (Usuario)oUser.Get(typeof(Usuario), int.Parse(Session["idUsuario"].ToString()));
            //oCon = (Configuracion)oCon.Get(typeof(Configuracion), "IdConfiguracion", 1, "IdEfector", oUser.IdEfector);
            string connReady = ConfigurationManager.ConnectionStrings["SIL_ReadOnly"].ConnectionString; ///Performance: conexion de solo lectura
            string cacheKey = "";

            Utility oUtil = new Utility();
            ///Carga de combos de tipos de servicios
            string m_ssql = "select idTipoServicio, nombre from Lab_TipoServicio WHERE (baja = 0)";
            cacheKey = "CAT_TipoServicio";
            Business.Helpers.ComboCache.CargarCombo(ddlServicio, cacheKey, m_ssql, "idTipoServicio", "nombre", connReady);

            //oUtil.CargarCombo(ddlServicio, m_ssql, "idTipoServicio", "nombre");
            ddlServicio.Items.Insert(0, new ListItem("Todos", "0"));
            CargarArea();

            ///Carga de combos de Origen
            m_ssql = "SELECT  idOrigen, nombre FROM LAB_Origen WHERE (baja = 0)";
              cacheKey = "CAT_Origen";
            Business.Helpers.ComboCache.CargarCombo(ddlOrigen, cacheKey, m_ssql, "idOrigen", "nombre", connReady);

            //oUtil.CargarCombo(ddlOrigen, m_ssql, "idOrigen", "nombre");
            ddlOrigen.Items.Insert(0, new ListItem("Todos", "0"));

            ///Carga de combos de Prioridad
            m_ssql = "SELECT idPrioridad, nombre FROM LAB_Prioridad WHERE     (baja = 0)";
            cacheKey = "CAT_Prioridad";
            Business.Helpers.ComboCache.CargarCombo(ddlPrioridad, cacheKey, m_ssql, "idPrioridad", "nombre", connReady);

            //oUtil.CargarCombo(ddlPrioridad, m_ssql, "idPrioridad", "nombre");
            ddlPrioridad.Items.Insert(0, new ListItem("Todos", "0"));



            m_ssql = @"SELECT E.idEfector, E.nombre
FROM Sys_Efector AS E
WHERE
(
    EXISTS
    (
        SELECT 1
        FROM LAB_ItemEfector AS IE with (nolock)
        WHERE IE.disponible = 1
          AND IE.idEfector = " + oUser.IdEfector.IdEfector.ToString() + @"
          AND IE.idEfector <> IE.idEfectorDerivacion
          AND IE.idEfectorDerivacion = E.idEfector
    )
    OR EXISTS
    (
        SELECT 1
        FROM LAB_ResultadoItem AS RI  with (nolock)
        WHERE RI.baja = 0
          AND RI.idEfector =  " + oUser.IdEfector.IdEfector.ToString() + @"
          AND RI.idEfector <> RI.idEfectorDeriva
          AND RI.idEfectorDeriva = E.idEfector
    )
) 
";
            if (Request["tipo"] == "resultado")
            {///Solo cargar resultados a los efectores externos al sil2
                m_ssql += @"
    AND NOT EXISTS
    (
        SELECT 1
        FROM LAB_Configuracion AS C  with (nolock)
        WHERE C.idEfector = E.idEfector
    )";
            }

            m_ssql += " ORDER BY E.nombre";
            // else
            //     m_ssql = "SELECT  E.idEfector, E.nombre " +
            //" FROM  Sys_Efector AS E " +
            //" where E.idEfector IN  (SELECT DISTINCT idEfectorDerivacion FROM   lab_itemEfector AS IE  WHERE Ie.disponible=1 and IE.idEfector<>Ie.idEfectorDerivacion and  IE.idEfector=" + oUser.IdEfector.IdEfector.ToString() + ")" +
            ////19.08.2026 Agregamos los efectores de derivacion de los resultados predefinidos
            //@" UNION
            //     SELECT E.idEfector, E.nombre
            //     FROM  Sys_Efector AS E
            //     where E.idEfector IN ( SELECT DISTINCT idEfectorDeriva FROM   LAB_ResultadoItem AS RI WHERE RI.baja= 0  and RI.idEfector<> RI.idEfectorDeriva and RI.idEfector= " + oUser.IdEfector.IdEfector.ToString() +" ) " +
            //"    ORDER BY E.nombre";
            //oUtil.CargarListBox(lstEfectores, m_ssql, "idEfector", "nombre");
            oUtil.CargarCombo(ddlEfector, m_ssql, "idEfector", "nombre");
            ddlEfector.Items.Insert(0, new ListItem("--Seleccione--", "0"));
            CargarItem();

            if (Request["tipo"] == "informe")
                CargarEstadoInforme();
            else
                CargarEstadoResultado();

            m_ssql = null;
            oUtil = null;
        }

        private void CargarEstadoInforme()
        {
            Utility oUtil = new Utility();
            string query_string = "SELECT idEstado,descripcion FROM LAB_DerivacionEstado where idEstado in (0,2)"; //SOLO ESTADOS Pendiente de derivar YNo Enviado
            oUtil.CargarRadioButton(rdbEstado, query_string, "idEstado", "descripcion");
            rdbEstado.Items.Insert(0, new ListItem("Todos", "-1"));

            rdbEstado.SelectedIndex = 1;
        }

        private void CargarEstadoResultado()
        {
            Utility oUtil = new Utility();
            string query_string = "SELECT idEstado,descripcion FROM LAB_DerivacionEstado where idEstado in (0,1,2)";
            oUtil.CargarRadioButton(rdbEstado, query_string, "idEstado", "descripcion");
            rdbEstado.SelectedIndex = 0;
        }




        private void CargarArea()
        {
            Utility oUtil = new Utility();
            ///Carga de combos de areas
            string m_ssql = "";
            if (ddlServicio.SelectedValue != "0")
                m_ssql = "select idArea, nombre from Lab_Area where baja=0    and idTipoServicio=" + ddlServicio.SelectedValue + " order by nombre";
            else
                m_ssql = "select idArea, nombre from Lab_Area where baja=0   order by nombre";
            oUtil.CargarCombo(ddlArea, m_ssql, "idArea", "nombre");
            ddlArea.Items.Insert(0, new ListItem("Todas", "0"));

            m_ssql = null;
            oUtil = null;

        }



        protected void lnkPDF_Click(object sender, EventArgs e)
        {
            // if (Page.IsValid) MostrarInforme("PDF");
        }

        protected void lnkImprimir_Click(object sender, EventArgs e)
        {
            //if (Page.IsValid) MostrarInforme("Imprimir");
        }

        protected void ddlServicio_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarArea();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Session["idUsuario"] != null)
                {
                    Usuario oUser = new Usuario();
                    oUser = (Usuario)oUser.Get(typeof(Usuario), int.Parse(Session["idUsuario"].ToString()));

                    DateTime fecha1 = DateTime.Parse(txtFechaDesde.Value);
                    DateTime fecha2 = DateTime.Parse(txtFechaHasta.Value);
                    string str_condicion = " 1= 1 AND fecha>='" + fecha1.ToString("yyyyMMdd") + "' and fecha<='" + fecha2.ToString("yyyyMMdd") + "'";

                    if (ddlOrigen.SelectedValue != "0")
                        str_condicion += " AND idOrigen = " + ddlOrigen.SelectedValue;
                    if (ddlPrioridad.SelectedValue != "0")
                        str_condicion += " AND idPrioridad = " + ddlPrioridad.SelectedValue;
                    if (ddlServicio.SelectedValue != "0")
                        str_condicion += " AND idTipoServicio = " + ddlServicio.SelectedValue;
                    if (ddlArea.SelectedValue != "0")
                        str_condicion += " AND idArea = " + ddlArea.SelectedValue;
                    if (ddlEfector.SelectedValue != "0")
                        str_condicion += " AND idEfectorDerivacion = " + ddlEfector.SelectedValue;
                    if (ddlItem.SelectedValue != "0")
                        str_condicion += " AND idItem = " + ddlItem.SelectedValue;
                    str_condicion += " AND idEfector= " + oUser.IdEfector.IdEfector.ToString();

                    DataTable dt = GetDataSet(str_condicion);

                    if (dt.Rows.Count > 0)
                    {
                        if (Request["tipo"] == "informe")
                            Response.Redirect("InformeList3.aspx?Parametros=" + str_condicion + "&Estado=" + rdbEstado.SelectedValue + "&Destino=" + ddlEfector.SelectedValue + "&Tipo=Alta", false);
                        else
                        if (Request["tipo"] == "resultado")
                            Response.Redirect("../Derivaciones/ResultadoEdit.aspx?Parametros=" + str_condicion + "&estado=" + rdbEstado.SelectedValue, false);

                    }
                    else
                    {
                        cvBotonBuscar.IsValid = false; //que de error sin enviar alert
                        cvBotonBuscar.ErrorMessage = "No hay coincidencias con los criterios ingresados.";
                    }

                }
                else
                    Response.Redirect("../FinSesion.aspx", false);
            }
        }

        protected void ddlEfector_SelectedIndexChanged(object sender, EventArgs e)
        {

            CargarItem();
            ddlItem.UpdateAfterCallBack = true;

        }

        private void CargarItem()
        {
            if (Session["idUsuario"] == null)
                Response.Redirect("../FinSesion.aspx", false);
            else
            {
                if (ddlEfector.SelectedValue != "0")
                {

                    Usuario oUser = new Usuario();
                    oUser = (Usuario)oUser.Get(typeof(Usuario), int.Parse(Session["idUsuario"].ToString()));


                    Utility oUtil = new Utility();
                    string m_ssql = @" SELECT  i.idItem, nombre as determinacion FROM lab_item I
                                     inner join LAB_ItemEfector IE on IE.idItem= I.iditem
                                     WHERE baja=0 AND (ie.disponible = 1) and Ie.idEfectorDerivacion =" + ddlEfector.SelectedValue +
                                     "  and IE.idEfector= " + oUser.IdEfector.IdEfector.ToString() +
                                   //27.08.2026 Incluir las practicas de las derivaciones automaticas
                                     " UNION select distinct i.idItem, nombre as determinacion " +
                                     "  from LAB_PracticaDeterminacion PD " +
                                     " inner join LAB_ResultadoItem RI ON RI.idItem = PD.idItemDeterminacion " +
                                     "  inner join lab_item I ON I.idItem = PD.idItemPractica " +
                                     "  Where RI.idEfector=" + oUser.IdEfector.IdEfector.ToString() + " and RI.idEfectorDeriva=" + ddlEfector.SelectedValue +
                                     "  and PD.idEfector=" + oUser.IdEfector.IdEfector.ToString()+
                                     " order by nombre";

                    //" SELECT  idItem, nombre as determinacion FROM lab_item WHERE baja=0 AND (disponible = 1) and idEfectorDerivacion =" + ddlEfector.SelectedValue + " order by nombre";
                    oUtil.CargarCombo(ddlItem, m_ssql, "idItem", "determinacion");


                    ddlItem.Items.Insert(0, new ListItem("Todas", "0"));
                }
            }
        }
      
        public DataTable GetDataSet(string parametros)
        {
            int estado = Convert.ToInt32(rdbEstado.SelectedValue);
            //verifica por estados
            string condicion = estado < 0 ? " AND estado in (0,2) " : " AND estado = " + estado;

            string m_strSQL = @" 
             SELECT  idDetalleProtocolo, estado, numero, convert(varchar(10), fecha,103) as fecha, dni, 
                 apellido + ' '+ nombre as paciente, determinacion, efectorderivacion, username, fechaNacimiento as edad, unidadEdad, sexo, observacion , 
                solicitante as especialista , isnull(idlote,0) as idLote , isnull(mot.descripcion,'') as motivo
             FROM  vta_LAB_Derivaciones vta left join LAB_DerivacionMotivoCancelacion mot on mot.idMotivo = vta.idMotivoCancelacion 
             WHERE " + parametros + condicion; //"  and estado = " + estado;
            //siempre verifica que no tenga lote porque es "Crear lote"
            //if(estado == 0) //Pendiente de derivar
            if(Request["tipo"] == "informe")
                m_strSQL += " and idlote = 0 ";//No tiene que tener lote asociado
            
            
           
            DataSet Ds = new DataSet();
            SqlConnection conn = (SqlConnection)NHibernateHttpModule.CurrentSession.Connection;
            SqlDataAdapter adapter = new SqlDataAdapter();
            adapter.SelectCommand = new SqlCommand(m_strSQL, conn);
            adapter.Fill(Ds);
            return Ds.Tables[0];
        }

        protected void cvBotonBuscar_ServerValidate(object source, ServerValidateEventArgs args) //LAB-158 se limita el filtro de fecha de las derivaciones por un rango de un año
        {
            if (Page.IsValid)
            {
                if (diferenciamayorunanio(DateTime.Parse(txtFechaDesde.Value), DateTime.Parse(txtFechaHasta.Value)) > 1)
                {
                    cvBotonBuscar.ErrorMessage = "No es posible generar información para mas de 1 año. Verifique.";
                    args.IsValid = false;
                }
            }
            else
            {

                cvBotonBuscar.ErrorMessage = "No hay coincidencias con los criterios ingresados.";
                args.IsValid = false;
            }
        }


        private double diferenciamayorunanio(DateTime desde, DateTime hasta)
        {
            double dif = 0;
            TimeSpan diferencia = hasta - desde;

            // 365.2425 días es la duración media de un año gregoriano (considerando años bisiestos)
            dif = diferencia.TotalDays / 365.2425;
            return dif;
        }
    }
}
