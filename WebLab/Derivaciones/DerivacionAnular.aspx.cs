using Business;
using Business.Data;
using Business.Data.Laboratorio;
using NHibernate;
using NHibernate.Expression;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
namespace WebLab.Derivaciones
{
    public partial class DerivacionAnular : System.Web.UI.Page
    {
        public Usuario oUsuario;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["idUsuario"] != null)
            {
                oUsuario = (Usuario)new Usuario().Get(typeof(Usuario), "IdUsuario", int.Parse(Session["idUsuario"].ToString()));

                if (!Page.IsPostBack)
                {
                    CargarListas();
                }
            }
            else
                Response.Redirect("../FinSesion.aspx", false);
        }


        private void CargarListas()
        {
            string connReady = ConfigurationManager.ConnectionStrings["SIL_ReadOnly"].ConnectionString; ///Performance: conexion de solo lectura
            string m_ssql = "SELECT idMotivo, descripcion FROM LAB_DerivacionMotivoCancelacion WHERE baja = 0";
            ///Caro: no se cachea por efector por que no hay motivo de cancelacion por efector
            ///            string cacheKey = $"CAT_MOT_{oUsuario.IdEfector.IdEfector}";
             string cacheKey = $"CAT_MOTIVOCAN";
            Business.Helpers.ComboCache.CargarCombo(ddlMotivoCancelacion, cacheKey, m_ssql, "idMotivo", "descripcion", connReady);

            ddlMotivoCancelacion.Items.Insert(0, new ListItem("--Seleccione--", "0"));

        }


        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            if (Page.IsValid)
            {
                string[] listaIdDetalles = Request["Lista"].Split('|');

                foreach (string idDetalle in listaIdDetalles)
                {
                    if (idDetalle != "")
                    {
                        DetalleProtocolo oDetalle = (DetalleProtocolo)new DetalleProtocolo().Get(typeof(DetalleProtocolo), int.Parse(idDetalle));
                        ISession m_session = NHibernateHttpModule.CurrentSession;
                        ICriteria crit = m_session.CreateCriteria(typeof(Business.Data.Laboratorio.Derivacion));
                        crit.Add(Expression.Eq("IdDetalleProtocolo", oDetalle));

                        IList lista = crit.List();
                        if (lista.Count > 0)
                        {
                            string resultadoDerivacion = "";
                            string resultadoCar = LimpiarEstadoDerivacion(oDetalle.ResultadoCar);

                            if (resultadoCar != "")
                                resultadoDerivacion = resultadoCar + " - No Derivado: " + ddlMotivoCancelacion.SelectedItem.Text;
                            else
                                resultadoDerivacion =  "No Derivado: " + ddlMotivoCancelacion.SelectedItem.Text;

                            foreach (Derivacion oDeriva in lista)
                            {
                                oDeriva.Estado = 2; //No enviado
                                oDeriva.IdUsuarioRegistro = oUsuario.IdUsuario;
                                oDeriva.FechaRegistro = DateTime.Now;
                                oDeriva.FechaResultado = DateTime.Parse("01/01/1900");
                                oDeriva.Idlote = 0;
                                oDeriva.IdMotivoCancelacion = int.Parse(ddlMotivoCancelacion.SelectedItem.Value);
                                oDeriva.Observacion = txtObservacion.Text;
                                oDeriva.Save();
                            }

                            //Cambia valores del detalle del protocolo
                            oDetalle.ResultadoCar = resultadoDerivacion;
                            oDetalle.ConResultado = false;
                            oDetalle.IdUsuarioResultado = oUsuario.IdUsuario;
                            oDetalle.FechaResultado = DateTime.Now;
                            oDetalle.Save();


                            //20.11.2026 Actualiza validadototal
                            if (oDetalle.IdProtocolo.ValidadoTotal("Derivacion", oUsuario.IdUsuario))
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

                            oDetalle.GrabarAuditoriaDetalleExtra("No Derivado", oUsuario.IdUsuario, "Motivo cancelacion: "+ddlMotivoCancelacion.SelectedItem.Text); //que se grabe el motivo de cancelacion
                        }
                    }
                }

                if(Request["idLote"] != "")
                {
                    LoteDerivacion lote = new LoteDerivacion();
                    lote = (LoteDerivacion)lote.Get(typeof(LoteDerivacion), int.Parse(Request["idLote"].ToString()));
                    lote.GrabarAuditoriaLoteDerivacion("Modifica", oUsuario.IdUsuario, "Se marcaron determinaciones como No Derivadas.");
                }
               

                lblMensaje.Text = "Se guardaron los cambios";
            }
            

        }

        private string LimpiarEstadoDerivacion(string resultadoCar)
        {
            if (string.IsNullOrWhiteSpace(resultadoCar))
                return "";

            string resultado = resultadoCar.Trim();

            string[] leyendas = {
                "No Derivado:",
                "Pendiente de derivar",
                "Pendiente para enviar ",
                "Enviado",
                "No Enviado",
                "Recibido"
            };

            foreach (string leyenda in leyendas)
            {
                if (resultado.StartsWith(leyenda, StringComparison.OrdinalIgnoreCase))
                    return "";
            }

            int posicion = resultado.IndexOf(" - ", StringComparison.Ordinal);

            if (posicion >= 0)
                resultado = resultado.Substring(0, posicion).TrimEnd();

            return resultado;
        }
    }
}