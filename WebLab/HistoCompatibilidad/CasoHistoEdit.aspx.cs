using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Business;
using Business.Data;
using Business.Data.Laboratorio;
using NHibernate;
using NHibernate.Expression;

namespace WebLab.HistoCompatibilidad
{
    public partial class CasoHistoEdit : Page
    {
        public Configuracion oC = new Configuracion();
        public Usuario oUser = new Usuario();

        private int Permiso
        {
            get { return ViewState["Permiso"] == null ? 0 : Convert.ToInt32(ViewState["Permiso"]); }
            set { ViewState["Permiso"] = value; }
        }

        private int IdCaso
        {
            get { int valor; return int.TryParse(id.Value, out valor) ? valor : 0; }
        }

        private bool EsNuevoCaso { get { return IdCaso == 0; } }

        private DataTable TablaProtocolos
        {
            get
            {
                DataTable dt = ViewState["TablaProtocolos"] as DataTable;
                if (dt == null)
                {
                    dt = new DataTable();
                    dt.Columns.Add("id");
                    dt.Columns.Add("idtipoparentesco");
                    dt.Columns.Add("nombre");
                    dt.Columns.Add("protocolo");
                    dt.Columns.Add("eliminar");
                    ViewState["TablaProtocolos"] = dt;
                }
                return dt;
            }
            set { ViewState["TablaProtocolos"] = value; }
        }

        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Session["idUsuario"] == null)
            {
                Response.Redirect("../FinSesion.aspx", true);
                return;
            }
            oUser = (Usuario)oUser.Get(typeof(Usuario), Convert.ToInt32(Session["idUsuario"]));
            oC = (Configuracion)oC.Get(typeof(Configuracion), "IdEfector", oUser.IdEfector);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            estatus.Visible = false;
            idServicio.Value = "3";
            int identificador = 0;
            string solicitado = Request.QueryString["id"];
            if (solicitado == null && Context.Items["id"] != null)
                solicitado = Context.Items["id"].ToString();

            if (!string.IsNullOrEmpty(solicitado))
                int.TryParse(solicitado, out identificador);

            id.Value = identificador.ToString();

            VerificaPermisos("Casos Histocompatibilidad");
            CargarListas();
            if (EsNuevoCaso) ConfigurarNuevoCaso();
            else MostrarDatos();
        }

        private void VerificaPermisos(string objeto)
        {
            if (Session["s_permiso"] == null)
            {
                Response.Redirect("../FinSesion.aspx", true);
                return;
            }
            Utility util = new Utility();
            Permiso = util.VerificaPermisos((ArrayList)Session["s_permiso"], objeto);
            if (Permiso == 0)
            {
                Response.Redirect("../AccesoDenegado.aspx", true);
                return;
            }
            if (Permiso == 1) AplicarSoloLectura();
        }

        private void AplicarSoloLectura()
        {
            btnGuardar.Visible = false;
            btnAgregar.Visible = false;
            btnEliminar.Visible = false;
            txtNombre.Enabled = false;
            txtCodigo.Enabled = false;
            ddlParentesco.Enabled = false;
            gvLista.Columns[2].Visible = false;
        }

        private bool VerificaPermisosObjeto(string objeto)
        {
            if (Session["s_permiso"] == null) return false;
            Utility util = new Utility();
            int permiso = util.VerificaPermisos((ArrayList)Session["s_permiso"], objeto);
            return permiso == 1 || permiso == 2;
        }

        private void ConfigurarNuevoCaso()
        {
            Label1.Text = "Nuevo Caso de Histocompatibilidad";
            pnlNumeroCaso.Visible = false;
            pnlProtocolos.Visible = true;
            btnGuardar.Text = "Crear Caso";
            btnEliminar.Visible = false;
            btnResultados0.Visible = false;
            ActualizarGrilla();
        }

        private void CargarListas()
        {
            Utility util = new Utility();
            const string sql = "SELECT idParentesco, nombre FROM LAB_Parentesco WITH (NOLOCK) WHERE baja = 0 ORDER BY nombre";
            util.CargarCombo(ddlParentesco, sql, "idParentesco", "nombre");
            ddlParentesco.Items.Insert(0, new ListItem("Seleccione un parentesco", "0"));
        }

       
        private void MostrarDatos()
        {
            ISession session = NHibernateHttpModule.CurrentSession;

            Business.Data.Laboratorio.CasoFiliacion oCaso = new Business.Data.Laboratorio.CasoFiliacion();
            oCaso = (Business.Data.Laboratorio.CasoFiliacion)oCaso.Get(typeof(Business.Data.Laboratorio.CasoFiliacion), int.Parse(id.Value));


            if (oCaso == null || oCaso.IdEfector != oUser.IdEfector)
                throw new UnauthorizedAccessException("Caso inexistente o de otro efector.");

            Label1.Text = "Caso de Histocompatibilidad";
            pnlNumeroCaso.Visible = true;
            lblTitulo.Text = oCaso.IdCasoFiliacion.ToString();
            txtNombre.Text = oCaso.Nombre;
            btnGuardar.Text = "Guardar Cambios";

            bool editable = Permiso == 2 && !oCaso.Baja &&
                (oCaso.IdUsuarioValida == 0 || VerificaPermisosObjeto("Valida Resultados"));
            if (!editable) AplicarSoloLectura();
            btnEliminar.Visible = editable;
            btnResultados0.Visible = !oCaso.Baja;
            if (oCaso.Baja) estatus.Text = "Caso anulado: " + oCaso.MotivoBaja;

            if (oCaso.IdUsuarioValida > 0)
                btnEliminar.Visible = false;

            ICriteria crit = session.CreateCriteria(typeof(CasoFiliacionProtocolo));
            crit.Add(Expression.Eq("IdCasoFiliacion", oCaso));
            IList existentes = crit.List();
            DataTable tabla = TablaProtocolos;
            foreach (CasoFiliacionProtocolo detalle in existentes)
            {
                TipoParentesco parentesco = new TipoParentesco();
                parentesco = (TipoParentesco)parentesco.Get(typeof(TipoParentesco), detalle.IdTipoParentesco);
                DataRow fila = tabla.NewRow();
                fila["id"] = detalle.IdProtocolo.Numero.ToString();
                fila["idtipoparentesco"] = detalle.IdTipoParentesco.ToString();
                fila["nombre"] = parentesco.Nombre;
                fila["protocolo"] = detalle.IdProtocolo.Numero + " - " +
                    detalle.IdProtocolo.IdPaciente.Apellido + " " + detalle.IdProtocolo.IdPaciente.Nombre;
                tabla.Rows.Add(fila);
            }
            TablaProtocolos = tabla;
            ActualizarGrilla();
        }

        private Protocolo BuscarProtocolo(string numero)
        {
            ISession session = NHibernateHttpModule.CurrentSession;
            ICriteria crit = session.CreateCriteria(typeof(Protocolo));
            crit.Add(Expression.Eq("Numero", numero));
            crit.Add(Expression.Eq("Baja", false));
            crit.Add(Expression.Eq("IdEfector", oUser.IdEfector));
            return (Protocolo)crit.UniqueResult();
        }

        private static bool ProtocoloValido(Protocolo protocolo)
        {
            return protocolo != null && protocolo.IdTipoServicio != null &&
                 protocolo.Estado >= 2;
        }

        protected void txtCodigo_TextChanged1(object sender, EventArgs e)
        {
            btnAgregar.Enabled = false;
            try
            {
                Protocolo protocolo = BuscarProtocolo(txtCodigo.Text.Trim());
                if (ProtocoloValido(protocolo))
                {
                    lblPaciente.Text = protocolo.IdPaciente.Apellido + " " + protocolo.IdPaciente.Nombre;
                    lblPaciente.ForeColor = System.Drawing.Color.Black;
                    btnAgregar.Enabled = Permiso == 2 && !CasoBloqueado();
                }
                else
                {
                    lblPaciente.Text = "Protocolo inexistente, de otro servicio o no terminado.";
                    lblPaciente.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception)
            {
                lblPaciente.Text = "No se pudo consultar el protocolo.";
                lblPaciente.ForeColor = System.Drawing.Color.Red;
            }
            btnAgregar.UpdateAfterCallBack = true;
            lblPaciente.UpdateAfterCallBack = true;
        }

        private bool CasoBloqueado()
        {
            if (EsNuevoCaso) return false;

            Business.Data.Laboratorio.CasoFiliacion oCaso = new Business.Data.Laboratorio.CasoFiliacion();
            oCaso = (Business.Data.Laboratorio.CasoFiliacion)oCaso.Get(typeof(Business.Data.Laboratorio.CasoFiliacion), int.Parse(id.Value));



            return oCaso == null || oCaso.IdEfector != oUser.IdEfector || oCaso.Baja ||
                (oCaso.IdUsuarioValida > 0 && !VerificaPermisosObjeto("Valida Resultados"));
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            if (Permiso != 2 || CasoBloqueado()) return;
            int parentesco;
            if (!int.TryParse(ddlParentesco.SelectedValue, out parentesco) || parentesco <= 0)
            {
                estatus.Text = "Seleccione un parentesco.";
                return;
            }
            string numero = txtCodigo.Text.Trim();
            Protocolo protocolo = BuscarProtocolo(numero);
            if (!ProtocoloValido(protocolo))
            {
                estatus.Text = "El protocolo no es válido.";
                return;
            }
            DataTable tabla = TablaProtocolos;
            foreach (DataRow fila in tabla.Rows)
            {
                if (fila["id"].ToString() == numero)
                {
                    estatus.Text = "El protocolo ya está agregado.";
                    return;
                }
            }
            DataRow nueva = tabla.NewRow();
            nueva["id"] = numero;
            nueva["idtipoparentesco"] = parentesco.ToString();
            nueva["nombre"] = ddlParentesco.SelectedItem.Text;
            nueva["protocolo"] = numero + " - " + protocolo.IdPaciente.Apellido + " " + protocolo.IdPaciente.Nombre;
            tabla.Rows.Add(nueva);
            TablaProtocolos = tabla;
            ActualizarGrilla();
            txtCodigo.Text = "";
            lblPaciente.Text = "";
            ddlParentesco.SelectedValue = "0";
            btnAgregar.Enabled = false;
            gvLista.UpdateAfterCallBack = true;
            txtCodigo.UpdateAfterCallBack = true;
            lblPaciente.UpdateAfterCallBack = true;
            ddlParentesco.UpdateAfterCallBack = true;
            btnAgregar.UpdateAfterCallBack = true;
        }

        private void ActualizarGrilla()
        {
            gvLista.DataSource = TablaProtocolos;
            gvLista.DataBind();
        }

        protected void gvLista_RowDataBound1(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            ImageButton boton = e.Row.FindControl("Eliminar") as ImageButton;
            DataRowView fila = e.Row.DataItem as DataRowView;
            if (boton != null && fila != null)
            {
                boton.CommandArgument = fila["id"].ToString();
                boton.Visible = Permiso == 2 && !CasoBloqueado();
            }
        }

        protected void gvLista_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Eliminar" || Permiso != 2 || CasoBloqueado()) return;
            string numero = e.CommandArgument.ToString();
            DataTable tabla = TablaProtocolos;
            foreach (DataRow fila in tabla.Select())
            {
                if (fila["id"].ToString() == numero)
                {
                    tabla.Rows.Remove(fila);
                    break;
                }
            }
            TablaProtocolos = tabla;
            ActualizarGrilla();
            gvLista.UpdateAfterCallBack = true;
        }

        protected void cvListaDeterminaciones_ServerValidate1(object source, ServerValidateEventArgs args)
        {
            args.IsValid = TablaProtocolos.Rows.Count > 0;
        }

        //protected void btnGuardar_Click(object sender, EventArgs e)
        //{
        //    Page.Validate("GuardarCaso");
        //    if (!Page.IsValid || Permiso != 2 || CasoBloqueado()) return;
        //    try
        //    {
        //        int idGuardado = GuardarCasoCompleto();
        //        Response.Redirect("CasoHistoEdit.aspx?id=" + idGuardado, false);
        //        Context.ApplicationInstance.CompleteRequest();
        //    }
        //    catch (Exception ex)
        //    {
        //        // Registrar ex con el mecanismo de logging del sistema.
        //        System.Diagnostics.Trace.TraceError("Error guardando Histocompatibilidad: " + ex);
        //        estatus.Text = "No se pudo guardar el caso. No se confirmaron cambios.";
        //    }
        //}

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            estatus.Visible = false;
            Page.Validate("GuardarCaso");

            if (!Page.IsValid)
                return;

            if (Permiso != 2 || CasoBloqueado())
                return;

            try
            {
                int idGuardado = GuardarCasoCompleto();

                Response.Redirect("CasoHistoEdit.aspx?id=" + idGuardado, false);

                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                estatus.Text=                    "Error al guardar caso de Histocompatibilidad: " + ex;

                estatus.Text +=                    "No se pudo guardar el caso. Intente nuevamente.";
                estatus.Visible = true;
            }
        }


        private int GuardarCasoCompleto()
        {
            ISession session = NHibernateHttpModule.CurrentSession;

            DataTable tabla = TablaProtocolos;

            bool nuevo = EsNuevoCaso;

            Business.Data.Laboratorio.CasoFiliacion caso;

            if (nuevo)
            {
                caso = new Business.Data.Laboratorio.CasoFiliacion();
                caso.IdTipoCaso = 0;
                caso.IdEfector = oUser.IdEfector;
                caso.IdUsuarioRegistro = oUser.IdUsuario;
                caso.FechaRegistro = DateTime.Now;

                caso.Objetivo = "";
                caso.Muestra = "";
                caso.Resultado = "";
                caso.Conclusion = "";
                caso.Metodo = "";
                caso.Amplificacion = "";
                caso.Analisis = "";
                caso.Software = "";
                caso.Marcoestudio = "";

                caso.FechaCarga = new DateTime(1900, 1, 1);
                caso.IdUsuarioCarga = 0;
                caso.FechaValida = new DateTime(1900, 1, 1);
                caso.IdUsuarioValida = 0;
                caso.FechaTransplante = new DateTime(1900, 1, 1);
            }
            else
            {
                caso = (Business.Data.Laboratorio.CasoFiliacion)
                    session.Get(
                        typeof(Business.Data.Laboratorio.CasoFiliacion),
                        IdCaso);
            }

            caso.Nombre = txtNombre.Text.Trim();
            caso.Save();

            GuardarDetalle(caso, tabla, session);

            caso.GrabarAuditoria(                nuevo ? "Graba" : "Modifica datos de caso",                oUser.IdUsuario,                "");

            return caso.IdCasoFiliacion;
        }

        private void GuardarDetalle(
            Business.Data.Laboratorio.CasoFiliacion caso,
            DataTable tabla,
            ISession session)
        {
            // Obtener los protocolos actualmente asociados al caso.
            ICriteria crit = session.CreateCriteria(
                typeof(CasoFiliacionProtocolo));

            crit.Add(Expression.Eq("IdCasoFiliacion", caso));

            IList existentes = crit.List();

            // Copiar los detalles para trabajar con una lista independiente.
            List<CasoFiliacionProtocolo> detallesActuales =
                existentes.Cast<CasoFiliacionProtocolo>().ToList();

            // 1. Eliminar asociaciones que ya no están en la grilla.
            foreach (CasoFiliacionProtocolo detalle in detallesActuales)
            {
                string numero = detalle.IdProtocolo.Numero.ToString();
                int parentesco = detalle.IdTipoParentesco;

                bool conservar = tabla.AsEnumerable().Any(fila =>
                    fila["id"].ToString() == numero &&
                    Convert.ToInt32(fila["idtipoparentesco"]) == parentesco);

                if (!conservar)
                {
                    Protocolo protocolo = detalle.IdProtocolo;

                    detalle.Delete();

                    protocolo.GrabarAuditoriaProtocolo(
                        "Desvinculado de caso " +
                        caso.IdCasoFiliacion.ToString(),
                        oUser.IdUsuario);
                }
            }

            // 2. Agregar asociaciones nuevas.
            foreach (DataRow fila in tabla.Rows)
            {
                string numero = fila["id"].ToString();
                int parentesco = Convert.ToInt32(
                    fila["idtipoparentesco"]);

                bool existe = detallesActuales.Any(detalle =>
                    detalle.IdProtocolo.Numero.ToString() == numero &&
                    detalle.IdTipoParentesco == parentesco);

                if (!existe)
                {
                    Protocolo protocolo = BuscarProtocolo(numero);

                    CasoFiliacionProtocolo detalle =
                        new CasoFiliacionProtocolo();

                    detalle.IdCasoFiliacion = caso;
                    detalle.IdProtocolo = protocolo;
                    detalle.IdTipoParentesco = parentesco;

                    detalle.Save();

                    protocolo.GrabarAuditoriaProtocolo(
                        "Vinculado a caso " +
                        caso.IdCasoFiliacion.ToString(),
                        oUser.IdUsuario);
                }
            }
        }

        protected void lnkRegresar_Click(object sender, EventArgs e)
        {        
            Server.Transfer("CasoList.aspx");
        }

        protected void btnResultados0_Click(object sender, EventArgs e)
        {
            if (IdCaso <= 0) return;
            Context.Items["id"] = IdCaso.ToString();
        ///    Context.Items["idServicio"] = "3";
            Context.Items["Desde"] = "Carga";
            Server.Transfer("CasoResultadoHisto.aspx");
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {

        }
    }
}
