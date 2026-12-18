using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Business;
using Business.Data.Laboratorio;
using System.Data;
using System.Data.SqlClient;
using CrystalDecisions.Web;
using NHibernate;
using NHibernate.Expression;
using System.Collections;
using System.Configuration;
using Business.Data;

namespace WebLab.Resultados
{
    public partial class AnalisisEdit : System.Web.UI.Page
    {
        private Random
     random = new Random();

        private static int
            TEST = 0;

        //private bool IsTokenValid()
        //{
        //    bool result = double.Parse(hidToken.Value) == ((double)Session["NextToken"]);
        //    SetToken();
        //    return result;
        //}

        //private void SetToken()
        //{
        //    double next = random.Next();
        //    hidToken.Value = next + "";
        //    Session["NextToken"] = next;
        //}
        Usuario oUser = new Usuario();

        Protocolo oProtocolo = new Protocolo();


       
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Session["idUsuarioValida"] != null)
                oUser = (Usuario)oUser.Get(typeof(Usuario), int.Parse(Session["idUsuarioValida"].ToString()));
            else 
                if(Request["Operacion"] != null && Request["Operacion"].ToString() == "Carga") //19.08.2026 si viene de carga que en el usuario ponga el logueado
                    oUser = (Usuario)oUser.Get(typeof(Usuario), int.Parse(Session["idUsuario"].ToString()));
                 else  
                    Response.Redirect("../FinSesion.aspx", false);

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["idUsuarioValida"] != null || (Request["Operacion"] != null && Request["Operacion"].ToString() == "Carga")) //19.08.2026 si viene de carga que permita continuar
            {
                if (!Page.IsPostBack)
                {
                    HFValidacionFallida.Value = "0";
                    //SetToken();
                    Business.Data.Laboratorio.Protocolo oRegistro = new Business.Data.Laboratorio.Protocolo();
                    oRegistro = (Business.Data.Laboratorio.Protocolo)oRegistro.Get(typeof(Business.Data.Laboratorio.Protocolo), int.Parse(Request["idProtocolo"].ToString()));

                    if (oRegistro.IdTipoServicio.IdTipoServicio == 5)

                        lblProtocolo.Text = oRegistro.Numero.ToString() + " " + oRegistro.getMuestra();
                    else

                        lblProtocolo.Text = oRegistro.Numero.ToString() + " " + oRegistro.IdPaciente.Apellido + " " + oRegistro.IdPaciente.Nombre;

                    CargarListas(oRegistro);
                    MuestraDatos();

                }

            }
            else
            {
                //Si se perdio la sesion le pida a la pagina padre que se redirija al login
                string script = "window.top.location.href = '../FinSesion.aspx';";
                ScriptManager.RegisterStartupScript(this, GetType(), "redirigirLogin", script, true);
                return;
            }
        }

        private void MuestraDatos()
        {
            //Actualiza los datos de los objetos : alta o modificacion .
        
            Business.Data.Laboratorio.Protocolo oRegistro = new Business.Data.Laboratorio.Protocolo();
            oRegistro = (Business.Data.Laboratorio.Protocolo)oRegistro.Get(typeof(Business.Data.Laboratorio.Protocolo), int.Parse(Request["idProtocolo"].ToString()));
          
            ddlMuestra.SelectedValue = oRegistro.IdMuestra.ToString();
         
            CargarItems(oRegistro);


            //12.11.2026 Volvemos a logica con NHibernate
            //Respetando Ordenamiento de la grilla por IdDetalleProtocolo

            ///Agregar a la tabla las determinaciones para mostrarlas en el gridview                             
            //dtDeterminaciones = (System.Data.DataTable)(Session["Tabla1"]);
            DetalleProtocolo oDetalle = new DetalleProtocolo();
             ISession m_session = NHibernateHttpModule.CurrentSession;
             ICriteria crit = m_session.CreateCriteria(typeof(DetalleProtocolo));
             crit.Add(Expression.Eq("IdProtocolo", oRegistro));
             crit.AddOrder(Order.Asc("IdDetalleProtocolo"));

             IList items = crit.List();


            // 2) Todas las derivaciones del protocolo en una sola consulta (sin IN de ids)
            IList derivaciones = m_session.CreateCriteria(typeof(Derivacion))
                .CreateAlias("IdDetalleProtocolo", "dp")
                .Add(Expression.Eq("dp.IdProtocolo", oRegistro))
                .List();

            Dictionary<int, Derivacion> derivacionesDict = new Dictionary<int, Derivacion>();
            foreach (Derivacion d in derivaciones)
                derivacionesDict[d.IdDetalleProtocolo.IdDetalleProtocolo] = d;


            // 3) Primer recorrido: un codigo compuesto puede tener mas de un iddetalle con derivacion
            // Guardamos el mayor estado de derivacion
            Dictionary<int, Derivacion> mejores = new Dictionary<int, Derivacion>(); //conserva la derivación con mayor estado
            Dictionary<int, int> estados = new Dictionary<int, int>();

            foreach (DetalleProtocolo oDet in items)
            {
                int idItem = oDet.IdItem.IdItem;
                // Calculamos el estado del detalle.
                int estado = 0;

                if (oDet.IdUsuarioValida > 0 || oDet.IdUsuarioValidaObservacion > 0)
                    estado = 2;
                else if (oDet.IdUsuarioResultado > 0 || oDet.IdUsuarioObservacion > 0 || oDet.Enviado == 2)
                    estado = 1;

                // Conservamos el estado más alto del ítem.
                int estadoActual;
                if (!estados.TryGetValue(idItem, out estadoActual) || estado > estadoActual)
                    estados[idItem] = estado;

                // Buscamos si este detalle tiene derivación.
                Derivacion oDeriva;
                if (derivacionesDict.TryGetValue(oDet.IdDetalleProtocolo, out oDeriva))
                {
                    if(oDeriva != null)
                    {
                        Derivacion mejorActual;
                        if (!mejores.TryGetValue(idItem, out mejorActual) || oDeriva.Estado > mejorActual.Estado)
                            mejores[idItem] = oDeriva;
                    }
                    
                }

                if(oDet.IdItem.esDerivado(oRegistro.IdEfector) && (oDet.TrajoMuestra == "No")) //Si la derivacion no tiene muestra no existe en LAB_derivacion
                    estados[idItem] = 2;
            }

            //string pivot = "";
            string sDatos = "", sDerivacion = "";
            string sDatosTablaOriginal = ""; ;
            HashSet<string> pivote = new HashSet<string>();
            int nro = 0;
            // 4) Segundo recorrido: misma lógica del código original (pivote), en el orden original
            foreach (DetalleProtocolo oDet in items)
             {
                 //if (pivot != oDet.IdItem.Nombre) //Debo cambiar la manera que verifica los repetidos,
                 // porque ahora cuando se regenera un subItem el IdDetalleProtocolo no es secuencial
                 // Y en la vista del protocolo se ve "duplicado"
                 if (pivote.Add(oDet.IdItem.Nombre)) // Si Add devuelve True es porque lo agrego sin problemas de duplicados
                 {
                    nro++;
                    int estado = estados[oDet.IdItem.IdItem];

                    //string estado = "0";
                    // if ((oDet.IdUsuarioValida > 0) || (oDet.IdUsuarioValidaObservacion > 0)) //validado
                    //     estado = "2";
                    // else
                    // {
                    //     if ((oDet.IdUsuarioResultado > 0) || (oDet.IdUsuarioObservacion > 0) || (oDet.Enviado == 2)) //cargado
                    //         estado = "1";
                    // }

                     if (sDatos == "")
                         sDatos = oDet.IdItem.Codigo + "#" + oDet.TrajoMuestra + "#" + estado;
                     else
                         sDatos += ";" + oDet.IdItem.Codigo + "#" + oDet.TrajoMuestra + "#" + estado;
                    //sDatos += "#" + oDet.IdItem.Codigo + "#" + oDet.IdItem.Nombre + "#" + oDet.TrajoMuestra + "@";                   
                    //pivot = oDet.IdItem.Nombre;

                    // Recuperamos la mejor derivación del ítem.
                    Derivacion oDeriva;
                    if (mejores.TryGetValue(oDet.IdItem.IdItem, out oDeriva))
                    {
                        if (sDerivacion == "")
                                sDerivacion = oDet.IdItem.Codigo + "#" + oDeriva.IdDerivacion + "#" + oDeriva.Estado;
                        else
                                sDerivacion += ";" + oDet.IdItem.Codigo + "#" + oDeriva.IdDerivacion + "#" + oDeriva.Estado;
                    }

                    // Copia original de las determinaciones.
                    string registro = nro + "#" +
                                      oDet.IdItem.Codigo + "#" +
                                      oDet.IdItem.Nombre + "#" +
                                      oDet.TrajoMuestra + "#" +
                                      estado;

                    sDatosTablaOriginal +=  (sDatosTablaOriginal == "" ? "" : "@") + registro;
                 }
 
            }

             TxtDatosCargados.Value = sDatos;
            TxtDatosDerivacion.Value = sDerivacion;
            TxtDatosTablaOriginal.Value = sDatosTablaOriginal;
            //TxtDatos.Value = sDatos;


        }
        

        protected void txtCodigoMuestra_TextChanged(object sender, EventArgs e)
        {
            try
            {
                Muestra oMuestra = new Muestra();
                oMuestra = (Muestra)oMuestra.Get(typeof(Muestra), "Codigo", txtCodigoMuestra.Text, "Baja", false);
                if (oMuestra != null) ddlMuestra.SelectedValue = oMuestra.IdMuestra.ToString();
                ddlMuestra.UpdateAfterCallBack = true;
            }
            catch (Exception ex)
            {
                string exception = "";
                while (ex != null)
                {
                    exception = ex.Message + "<br>";

                }
            }
        }

        protected void ddlMuestra_SelectedIndexChanged(object sender, EventArgs e)
        {

            mostrarCodigoMuestra();

        }

        private void mostrarCodigoMuestra()
        {
            if (ddlMuestra.SelectedValue != "0")
            {
                Muestra oMuestra = new Muestra();
                oMuestra = (Muestra)oMuestra.Get(typeof(Muestra), int.Parse(ddlMuestra.SelectedValue));
                if (oMuestra != null) txtCodigoMuestra.Text = oMuestra.Codigo;
                txtCodigoMuestra.UpdateAfterCallBack = true;
            }
        }

        private void CargarListas(Protocolo oRegistro)
        {
            Utility oUtil = new Utility();
            ////Solo cargar las listas deplegables con las determinaciones disponibles en este momento.
            string connReady = ConfigurationManager.ConnectionStrings["SIL_ReadOnly"].ConnectionString; ///Performance: conexion de solo lectura

            string str_condicion = oRegistro.IdTipoServicio.IdTipoServicio.ToString();
            if (oRegistro.IdTipoServicio.IdTipoServicio == 5)
                str_condicion = "1,3";

            ////Caro mejorar el tiposervicio=5
            string m_ssql = "SELECT I.idItem as idItem, I.nombre + ' - ' + I.codigo as nombre " +                       
                        " FROM Lab_item I with (nolock) " +
                        " inner join lab_itemEfector IE  with (nolock) on I.idItem= IE.idItem and Ie.idefector=" + oRegistro.IdEfector.IdEfector.ToString() + //MultiEfector 
                        " INNER JOIN Lab_area A  (nolock) ON A.idArea= I.idArea " +
                        " where A.baja=0 and I.baja=0 and IE.disponible=1 " +
                        " and  A.idtipoServicio in ("+str_condicion+") AND (I.tipo= 'P') order by I.nombre ";
            //if (oRegistro.IdTipoServicio.IdTipoServicio==5)
            //    m_ssql = "SELECT I.idItem as idItem, I.nombre + ' - ' + I.codigo as nombre " +
            //      " FROM Lab_item I  with (nolock)  " +
            //      " INNER JOIN Lab_area A with (nolock) ON A.idArea= I.idArea " +
            //      " where A.baja=0 and I.baja=0 and  I.disponible=1 and A.idtipoServicio (1,3) AND (I.tipo= 'P') order by I.nombre ";

            oUtil.CargarCombo(ddlItem, m_ssql, "idItem", "nombre", connReady);

            //////Caro, ver por que hay un cargarlistas para llenarddlitem

            /////Carga de determinaciones para la 
            //CargarItems(oRegistro);

            //CargarDiagnosticosFrecuentes();

            //Carga de combo de rutinas
            ///Correccion multiEfector
            m_ssql = @"SELECT idRutina, nombre FROM Lab_Rutina with (nolock) where baja=0 and IdEfector= " + oRegistro.IdEfector.IdEfector.ToString() +
                @" and idTipoServicio= " + oRegistro.IdTipoServicio.IdTipoServicio.ToString() + " order by nombre ";
            if (oRegistro.IdTipoServicio.IdTipoServicio == 5)
                m_ssql = "SELECT idRutina, nombre FROM Lab_Rutina with (nolock) where baja=0 and IdEfector= " + oRegistro.IdEfector.IdEfector.ToString() + " and idTipoServicio in (1, 3) order by nombre ";

            oUtil.CargarCombo(ddlRutina, m_ssql, "idRutina", "nombre", connReady);
            ddlRutina.Items.Insert(0, new ListItem("Seleccione una rutina", "0"));

            //ddlItem.UpdateAfterCallBack = true;
            //ddlRutina.UpdateAfterCallBack = true;


            if ((oRegistro.IdTipoServicio.IdTipoServicio == 3) || (oRegistro.IdTipoServicio.IdTipoServicio == 5))
            {
                ////////////Carga de combos de Muestras
                pnlMuestra.Visible = true;
                m_ssql = "SELECT idMuestra, nombre + ' - ' + codigo as nombre FROM LAB_Muestra with (nolock)   order by nombre ";
                oUtil.CargarCombo(ddlMuestra, m_ssql, "idMuestra", "nombre", connReady);
                ////////////////7
            }
            m_ssql = null;
            oUtil = null;
        }



        private void CargarItems(Protocolo oRegistro)
        {

            Utility oUtil = new Utility();
            string str_condicion = oRegistro.IdTipoServicio.IdTipoServicio.ToString();
            if (oRegistro.IdTipoServicio.IdTipoServicio == 5)
                str_condicion = "1,3";


            /////Cargar las determinaciones disponibles ahora y las que estan en el protocolo
            string m_ssql = @"SELECT I.idItem as idItem, I.codigo as codigo, I.nombre as nombre, I.nombre + ' - ' + I.codigo as nombreLargo, IE.disponible 
                            FROM Lab_item I with (nolock) 
                            inner join lab_itemEfector IE  with (nolock) on I.idItem= IE.idItem and Ie.idefector=" + oRegistro.IdEfector.IdEfector.ToString() + 
                            @"INNER JOIN Lab_area A  (nolock) ON A.idArea= I.idArea 
                            where (A.baja=0 and I.baja=0 and IE.disponible=1  and  A.idtipoServicio in (" + str_condicion + @") AND (I.tipo= 'P') )
                            or exists(select 1 from LAB_DetalleProtocolo p WHERE p.iditem = I.iditem and idProtocolo = "+oRegistro.IdProtocolo.ToString()+")  order by I.nombre ";            
            
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SIL_ReadOnly"].ConnectionString); ///Performance: conexion de solo lectura
            SqlDataAdapter da = new SqlDataAdapter(m_ssql,  conn);
            DataSet ds = new DataSet();
            da.Fill(ds, "T");

            ///Caro: no hace falta cargar ddlitem; ya se cargó en CargarLists()
            ///ddlItem.Items.Insert(0, new ListItem("", "0"));

            string sTareas = "";
            for (int i = 0; i < ds.Tables["T"].Rows.Count; i++)
            {
                sTareas += "#" + ds.Tables["T"].Rows[i][1].ToString() + "#" + ds.Tables["T"].Rows[i][2].ToString() + "#" + ds.Tables["T"].Rows[i][4].ToString() + "@";
            }
            txtTareas.Value = sTareas;         

            m_ssql = null;
            oUtil = null;
        }


        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            { ///Verifica si se trata de un alta o modificacion de protocolo               
                Business.Data.Laboratorio.Protocolo oRegistro = new Business.Data.Laboratorio.Protocolo();
                oRegistro = (Business.Data.Laboratorio.Protocolo)oRegistro.Get(typeof(Business.Data.Laboratorio.Protocolo), int.Parse(Request["idProtocolo"].ToString()));
                if (oRegistro != null)
                {
                    Guardar(oRegistro);
                }
                //19.08.2026 Si viene de Operacion=Carga cuando recarga la pagina volver a ponerle el request
               /* if (Request["Operacion"] != null && Request["Operacion"].ToString() == "Carga")

                    Response.Redirect("AnalisisEdit.aspx?idProtocolo=" + oRegistro.IdProtocolo.ToString() + "&Operacion=Carga", false);
                else*/
                    Response.Redirect("AnalisisEdit.aspx?idProtocolo=" + oRegistro.IdProtocolo.ToString() + "&Operacion=" + Request["Operacion"], false);
            }
               

        }

    
     


      


     

        private void Guardar(Business.Data.Laboratorio.Protocolo oRegistro)
        {
            //if (IsTokenValid())
            //{
            //    TEST++;
            if (HayCambiosDeterminaciones())
                GuardarDetalle(oRegistro);
            //}
           // oRegistro.GrabarAuditoriaProtocolo(Request["Operacion"].ToString(), int.Parse(Session["idUsuario"].ToString()));
            //16.11.2026
            //Cambiar el estado del protocolo 
            if (oRegistro.ValidadoTotal(Request["Operacion"].ToString(), int.Parse(oUser.IdUsuario.ToString())))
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
                    // oRegistro.FechaFinalizacion = DateTime.Parse("01/01/1900");
                    oRegistro.Estado = 1;//en proceso
                                         // oProtocolo.ActualizarResultados(Request["Operacion"].ToString(), int.Parse(Session["idUsuario"].ToString()));
                }
                else
                {
                    oRegistro.Estado = 0;
                }

            }
            oRegistro.Save();
        }

        


     


        private void GuardarDetalle(Business.Data.Laboratorio.Protocolo oRegistro)
        {
            int dias_espera = 0;
            string[] tabla = TxtDatos.Value.Split('@');
            ISession m_session = NHibernateHttpModule.CurrentSession;

            string recordar_practicas = "";

            for (int i = 0; i < tabla.Length - 1; i++)
            {
                string[] fila = tabla[i].Split('#');


                string codigo = fila[1].ToString();


                if (recordar_practicas == "")
                    recordar_practicas = codigo + "#Si#False";
                else
                    recordar_practicas += ";" + codigo + "#Si#False";

                if (codigo != "")
                {
                    Item oItem = new Item();
                    oItem = (Item)oItem.Get(typeof(Item), "Codigo", codigo, "Baja", false);

                    string trajomuestra = fila[3].ToString();

                    ICriteria crit = m_session.CreateCriteria(typeof(DetalleProtocolo));
                    crit.Add(Expression.Eq("IdProtocolo", oRegistro));
                    crit.Add(Expression.Eq("IdItem", oItem));
                    IList listadetalle = crit.List();
                    if (listadetalle.Count == 0)
                    { //// si no está lo agrego --- si ya está no hago nada


                        DetalleProtocolo oDetalle = new DetalleProtocolo();
                        //Item oItem = new Item();
                        oDetalle.IdProtocolo = oRegistro;
                        oDetalle.IdEfector = oRegistro.IdEfector;



                        oDetalle.IdItem = oItem; // (Item)oItem.Get(typeof(Item), "Codigo", codigo);

                        if (dias_espera < oDetalle.IdItem.Duracion) dias_espera = oDetalle.IdItem.Duracion;

                        /*CheckBox a = ((CheckBox)(row.Cells[0].FindControl("CheckBox1")));
                        if (a.Checked)
                            oDetalle.TrajoMuestra = "Si";
                        else*/

                        if (trajomuestra == "true")
                        {
                            oDetalle.TrajoMuestra = "No";
                            oDetalle.FechaResultado = DateTime.Now;
                            oDetalle.GrabarAuditoriaDetalleProtocolo("Sin Muestra", oUser.IdUsuario);
                        }
                        else
                        {
                            oDetalle.TrajoMuestra = "Si";
                            oDetalle.FechaResultado = DateTime.Parse("01/01/1900");
                        }
                    


                        oDetalle.FechaResultado = DateTime.Parse("01/01/1900");
                        oDetalle.FechaValida = DateTime.Parse("01/01/1900");
                        oDetalle.FechaControl = DateTime.Parse("01/01/1900");
                        oDetalle.FechaImpresion = DateTime.Parse("01/01/1900");
                        oDetalle.FechaEnvio = DateTime.Parse("01/01/1900");
                        oDetalle.FechaObservacion = DateTime.Parse("01/01/1900");
                        oDetalle.FechaValidaObservacion = DateTime.Parse("01/01/1900");
                        oDetalle.FechaPreValida = DateTime.Parse("01/01/1900");
                        oDetalle.Informable = oItem.GetInformableEfector(oUser.IdEfector);
                        oDetalle.EstadoValidacion = "";
                        GuardarDetallePractica(oDetalle);

                        // GuardarDerivacion(oDetalle);
                        //oDetalle.GuardarDerivacion(oUser);
                    }
                    else  //si ya esta actualizo si trajo muestra o no
                    {
                        foreach (DetalleProtocolo oDetalle in listadetalle)
                        {
                            if (trajomuestra == "true")
                            {
                                if (oDetalle.TrajoMuestra == "Si") // estaba grabado Si
                                {
                                    oDetalle.TrajoMuestra = "No";
                                    oDetalle.GrabarAuditoriaDetalleProtocolo("Sin Muestra", oUser.IdUsuario); //20.08.2026 guardar auditoria de cambio de muestra
                                    //02.11.2026  Cambio de “Con muestra” a “Sin muestra” . Si tiene derivacion asociada pendiente se elimina.
                                    Business.Data.Laboratorio.Derivacion oDev = new Business.Data.Laboratorio.Derivacion();
                                    oDev = (Business.Data.Laboratorio.Derivacion)oDev.Get(typeof(Business.Data.Laboratorio.Derivacion), "IdDetalleProtocolo", oDetalle);
                                    if (oDev != null)
                                    {
                                        oDetalle.GrabarAuditoriaDetalleProtocolo("Elimina Derivacion", oUser.IdUsuario);
                                        oDev.Delete();
                                        // A DEFINIR: que hacer con determinaciones validadas que tenian derivacion
                                        //automatica y se marcaron s/muestra
                                        oDetalle.ResultadoCar = string.Empty;
                                    }
                                }

                              
                            }
                            else // // Cambia a Con Muestra (trajomuestra == "false"
                            {
                                if (oDetalle.TrajoMuestra == "No") // Anteriormente estaba Sin Muestra
                                {
                                    oDetalle.GrabarAuditoriaDetalleProtocolo("Con Muestra", oUser.IdUsuario); //20.08.2026 guardar auditoria de cambio de muestra
                                    oDetalle.TrajoMuestra = "Si";

                                    /* Bug sobre la edición de determinaciones con la marca “sin muestra”:
                                    * Si se genero el protocolo con un analisis "S/muestra" de una practica no se generan los idItem del diagrama
                                    * (porque GuardarDetallePractica solo actualizaba TrajoMuestra del codigo de la practica)
                                    * Correcion: si en Validacion se cambia a "Con muestra",se regeneran los detalles faltantes de la practica
                                    */
                                    if (oDetalle.IdItem == oDetalle.IdSubItem &&
                                   (oRegistro.IdTipoServicio.IdTipoServicio == 1 || oRegistro.IdTipoServicio.IdTipoServicio == 3)) //Solo pasa en Labo y Microbiologia, en NO Pacientes se generan todos los items sin muesta
                                    {
                                        /* Si ValidadoTotal (en ProtocoloEdit2) cargó idUsuarioValida por un caso de
                                        * "sin muestra"   se debe resetear idUsuarioValida para evitar inconsistencias 
                                        */

                                        //Caso 1:  el análisis aún no tiene resultados (simple o compuesto),
                                        if (!oDetalle.ConResultado)
                                        {
                                            oDetalle.IdUsuarioValida = 0;
                                            oDetalle.FechaValida = DateTime.Parse("01/01/1900");
                                        }

                                        //Caso 2: Es derivacion. 
                                        //Los analisis Derivados no tienen IdUsuarioValida, solo idUsuarioResultado
                                        if (oDetalle.ResultadoCar == "Pendiente de derivar")
                                        {
                                            oDetalle.IdUsuarioValida = 0;
                                            oDetalle.FechaValida = DateTime.Parse("01/01/1900");
                                        }

                                        /*  Si es un analisis Compuesto Regenero analisis.
                                         *  Considero idItem = idSubItem
                                         */

                                        if (oItem.IdCategoria == 1)
                                            GuardarDetallePractica(oDetalle, true); //true -->  se omite si es Derivacion para no generar una nueva Derivacion
                                    }

                                    //02.11.2026 Genero la derivacion 
                                    oDetalle.GuardarDerivacion(oUser);

                                    //11.11.2026 Correccion que se genere la derivación de las determinaciones simples contenidas en compuestas.
                                    if (oDetalle.IdItem != oDetalle.IdSubItem)
                                        oDetalle.GuardarDerivacionPractica(oUser); 
                                }
                                   
                            }
                            oDetalle.Save();
                        }

                    }
                }
            }

         


            
                // Modificacion de protocolo en proceso: Elimina los detalles que no se ingresaron por pantalla         
                //  ISession m_session = NHibernateHttpModule.CurrentSession;
                ICriteria critBorrado = m_session.CreateCriteria(typeof(DetalleProtocolo));
                critBorrado.Add(Expression.Eq("IdProtocolo", oRegistro));
                IList detalleaBorrar = critBorrado.List();
                if (detalleaBorrar.Count > 0)
                {
                    foreach (DetalleProtocolo oDetalle in detalleaBorrar)
                    {
                        bool noesta = true;
                        //oDetalle.Delete();                     
                        //string[] tablaAux = TxtDatos.Value.Split('@');
                        for (int i = 0; i < tabla.Length - 1; i++)
                        {
                            string[] fila = tabla[i].Split('#');
                            string codigo = fila[1].ToString();
                            if (codigo != "")
                            {
                                if (codigo == oDetalle.IdItem.Codigo) noesta = false;

                            }
                        }
                        if (noesta)
                        {
                            oDetalle.GrabarAuditoriaDetalleProtocolo("Elimina", int.Parse(Session["idUsuario"].ToString()));
                            //02.11.2026  Se borra si existe la derivacion asociada pendiente (se verifico en serverValidate que no esta en gestion)
                            Business.Data.Laboratorio.Derivacion oDev = new Business.Data.Laboratorio.Derivacion();
                            oDev = (Business.Data.Laboratorio.Derivacion)oDev.Get(typeof(Business.Data.Laboratorio.Derivacion), "IdDetalleProtocolo", oDetalle);
                            if (oDev != null)
                            {
                                oDetalle.GrabarAuditoriaDetalleProtocolo("Elimina Derivacion", oUser.IdUsuario);
                                oDev.Delete(); //Primero borro la derivacion para tener la referencia del detalle
                            }

                            oDetalle.Delete();
                        }
                    }
                }
            

            Configuracion oCon = new Configuracion(); oCon = (Configuracion)oCon.Get(typeof(Configuracion), "IdEfector", oRegistro.IdEfector);

            //if (oCon.TipoCalculoDiasRetiro == 0)

            if (oRegistro.IdOrigen.IdOrigen == 1) /// Solo calcula con Calendario si es Externo
                if (oCon.TipoCalculoDiasRetiro == 0)  //Calcula con los días de espera del analisis
                    oRegistro.FechaRetiro = oRegistro.CalcularCalendarioEntrega(oRegistro.Fecha.AddDays(dias_espera));
                else   // calcula con los días predeterminados de espera
                    oRegistro.FechaRetiro = oRegistro.CalcularCalendarioEntrega(oRegistro.Fecha.AddDays(oCon.DiasRetiro));
            else
                oRegistro.FechaRetiro = oRegistro.Fecha.AddDays(dias_espera);

            //Para casos de modificacion, si cambio el tipo de Muestra que tambien contemple el Servicio 5
            if( oRegistro.IdTipoServicio.IdTipoServicio==3 || oRegistro.IdTipoServicio.IdTipoServicio == 5) oRegistro.IdMuestra = int.Parse(ddlMuestra.SelectedValue);
            oRegistro.Save();


        }
        //private void GuardarDetalle2(Business.Data.Laboratorio.Protocolo oRegistro)
        //{
        //    ///Eliminar los detalles para volverlos a crear            
        //    ISession m_session = NHibernateHttpModule.CurrentSession;
        //    ICriteria crit = m_session.CreateCriteria(typeof(DetalleProtocolo));
        //    crit.Add(Expression.Eq("IdProtocolo", oRegistro));
        //    IList detalle = crit.List();
        //    if (detalle.Count > 0)
        //    {
        //        foreach (DetalleProtocolo oDetalle in detalle)
        //        {
        //            oDetalle.Delete();
        //        }
        //    }


        //    int dias_espera = 0;
        //    string[] tabla = TxtDatos.Value.Split('@');

        //    for (int i = 0; i < tabla.Length - 1; i++)
        //    {
        //        string[] fila = tabla[i].Split('#');


        //        string codigo = fila[1].ToString();
        //        if (codigo != "")
        //        {
        //            DetalleProtocolo oDetalle = new DetalleProtocolo();
        //            Item oItem = new Item();
        //            oDetalle.IdProtocolo = oRegistro;
        //            oDetalle.IdEfector = oRegistro.IdEfector;

        //            string trajomuestra = fila[3].ToString();

        //            oDetalle.IdItem = (Item)oItem.Get(typeof(Item), "Codigo", codigo);

        //            if (dias_espera < oDetalle.IdItem.Duracion) dias_espera = oDetalle.IdItem.Duracion;

        //            /*CheckBox a = ((CheckBox)(row.Cells[0].FindControl("CheckBox1")));
        //            if (a.Checked)
        //                oDetalle.TrajoMuestra = "Si";
        //            else*/

        //            if (trajomuestra == "true")
        //                oDetalle.TrajoMuestra = "No";
        //            else
        //                oDetalle.TrajoMuestra = "Si";


        //            oDetalle.FechaResultado = DateTime.Parse("01/01/1900");
        //            oDetalle.FechaValida = DateTime.Parse("01/01/1900");
        //            oDetalle.FechaControl = DateTime.Parse("01/01/1900");
        //            oDetalle.FechaImpresion = DateTime.Parse("01/01/1900");
        //            oDetalle.FechaEnvio = DateTime.Parse("01/01/1900");
        //            oDetalle.FechaObservacion = DateTime.Parse("01/01/1900");
        //            oDetalle.FechaValidaObservacion = DateTime.Parse("01/01/1900");
        //            GuardarDetallePractica(oDetalle);
        //        }
        //    }


        //    Configuracion oCon = new Configuracion(); oCon = (Configuracion)oCon.Get(typeof(Configuracion), "IdEfector", oRegistro.IdEfector);
        //  //  DateTime fechaentrega;
        //    //if (oCon.TipoCalculoDiasRetiro == 0)

        //    if (oRegistro.IdOrigen.IdOrigen == 1) /// Solo calcula con Calendario si es Externo
        //        if (oCon.TipoCalculoDiasRetiro == 0)  //Calcula con los días de espera del analisis
        //            oRegistro.FechaRetiro = oRegistro.CalcularCalendarioEntrega(oRegistro.Fecha.AddDays(dias_espera));
        //        else   // calcula con los días predeterminados de espera
        //            oRegistro.FechaRetiro = oRegistro.CalcularCalendarioEntrega(oRegistro.Fecha.AddDays(oCon.DiasRetiro));
        //    else
        //        oRegistro.FechaRetiro = oRegistro.Fecha.AddDays(dias_espera);




        //    oRegistro.Save();


        //}



        private void GuardarDetallePractica(DetalleProtocolo oDet, bool regenera = false)
        {
            //Alta normal (regenera = false) → el código funciona como antes
            // Modificación con regeneración(regenera = true) → se omite si es Derivacion para no generar una nueva Derivacion

            if (!regenera && oDet.VerificarSiEsDerivable(oDet.IdProtocolo.IdEfector)) //oDet.IdItem.IdEfector.IdEfector != oDet.IdItem.IdEfectorDerivacion.IdEfector) //Si es un item derivable no busca hijos y guarda directamente.
            {
                oDet.IdSubItem = oDet.IdItem;
                oDet.Save();
                oDet.GuardarValorReferencia();
                //Guarda Derivacion
                if (oDet.TrajoMuestra == "Si")  //02.11.2026 Se genera derivacion solo si trajo muestra
                     oDet.GuardarDerivacion(oUser);

            }
            else
            {
                ISession m_session = NHibernateHttpModule.CurrentSession;
                ICriteria crit = m_session.CreateCriteria(typeof(PracticaDeterminacion));
                crit.Add(Expression.Eq("IdItemPractica", oDet.IdItem));
                crit.Add(Expression.Eq("IdEfector", oDet.IdProtocolo.IdEfector));
                IList detalle = crit.List();
                if (detalle.Count > 0)
                {
                    int i = 1;
                    foreach (PracticaDeterminacion oSubitem in detalle)
                    {
                        if (oSubitem.IdItemDeterminacion != 0)
                        {
                            Item oSItem = new Item();
                            oSItem=(Item)oSItem.Get(typeof(Item), oSubitem.IdItemDeterminacion);
                            if (i == 1)
                            {
                                //oDet.IdSubItem = oSItem;
                                //oDet.Save();      
                                if (oDet.TrajoMuestra == "Si")
                                {
                                    oDet.IdSubItem = oSItem;
                                    oDet.FechaResultado = DateTime.Parse("01/01/1900");
                                    //10.11.2026 Correccion que se genere la derivación de las determinaciones simples contenidas en compuestas.
                                    oDet.Save();
                                    oDet.GuardarDerivacionPractica(oUser);
                                }
                                else
                                {
                                    oDet.IdSubItem = oDet.IdItem;  //no trajo muestra le pone el mismo id
                                    oDet.FechaResultado = DateTime.Now;
                                }

                                oDet.Save();
                                oDet.GuardarSinInsumo();
                                oDet.GuardarValorReferencia();
                                if (oDet.TrajoMuestra == "No")
                                    oDet.GrabarAuditoriaDetalleProtocolo("Sin Muestra", oUser.IdUsuario);
                            }
                            else
                            {
                                if (oDet.TrajoMuestra == "Si")  // sino trajo muestra no guardo el detalle
                                {
                                    DetalleProtocolo oDetalle = new DetalleProtocolo();
                                    oDetalle.IdProtocolo = oDet.IdProtocolo;
                                    oDetalle.IdEfector = oDet.IdEfector;
                                    oDetalle.IdItem = oDet.IdItem;
                                    oDetalle.IdSubItem = oSItem;
                                    oDetalle.TrajoMuestra = oDet.TrajoMuestra;
                                    oDetalle.Informable = oSItem.Informable;

                                    oDetalle.FechaResultado = DateTime.Parse("01/01/1900");
                                    oDetalle.FechaValida = DateTime.Parse("01/01/1900");
                                    oDetalle.FechaControl = DateTime.Parse("01/01/1900");
                                    oDetalle.FechaImpresion = DateTime.Parse("01/01/1900");
                                    oDetalle.FechaEnvio = DateTime.Parse("01/01/1900");
                                    oDetalle.FechaObservacion = DateTime.Parse("01/01/1900");
                                    oDetalle.FechaValidaObservacion = DateTime.Parse("01/01/1900");
                                    oDetalle.FechaPreValida = DateTime.Parse("01/01/1900");
                                    oDetalle.EstadoValidacion = "";
                                    oDetalle.Save();
                                    oDetalle.GuardarSinInsumo();
                                    oDetalle.GuardarValorReferencia();
                                    //10.11.2026 Correccion que se genere la derivación de las determinaciones simples contenidas en compuestas.
                                    oDetalle.GuardarDerivacionPractica(oUser);
                                }
                            }
                            i = i + 1;
                        }//fin if
                    }//fin foreach
                }
                else
                {
                    oDet.IdSubItem = oDet.IdItem;
                    oDet.Informable = oDet.IdSubItem.GetInformableEfector(oUser.IdEfector);
                    oDet.EstadoValidacion = "";
                    oDet.Save();
                    oDet.GuardarSinInsumo();
                    oDet.GuardarValorReferencia();
                    if (oDet.TrajoMuestra == "No")
                        oDet.GrabarAuditoriaDetalleProtocolo("Sin Muestra", oUser.IdUsuario);
                    
                }//fin   if (detalle.Count > 0)  
            }

        }

        

        protected void ddlSexo_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Si el sexo es femenino se habilita la selecció de Embarazada
            // HabilitarEmbarazada();
        }



        protected void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        protected void ddlItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            ///////Con la selección del item se muestra el codigo
            if (ddlItem.SelectedValue != "0")
            {
                Item oItem = new Item();
                oItem = (Item)oItem.Get(typeof(Item), int.Parse(ddlItem.SelectedValue));
                txtCodigo.Text = oItem.Codigo;

            }
            else
                txtCodigo.Text = "";

            txtCodigo.UpdateAfterCallBack = true;


        }



        

        protected void txtCodigo_TextChanged1(object sender, EventArgs e)
        {

        }

        



        protected void btnAgregarRutina_Click(object sender, EventArgs e)
        {
            // if (ddlRutina.SelectedValue != "0")
            // AgregarRutina();           

        }

        private void AgregarRutina()
        {
            Rutina oRutina = new Rutina();
            oRutina = (Rutina)oRutina.Get(typeof(Rutina), int.Parse(ddlRutina.SelectedValue));

            ISession m_session = NHibernateHttpModule.CurrentSession;
            ICriteria crit = m_session.CreateCriteria(typeof(DetalleRutina));
            crit.Add(Expression.Eq("IdRutina", oRutina));
            crit.AddOrder(Order.Asc("IdDetalleRutina"));


            IList detalle = crit.List();
           
                string codigos = "";
                foreach (DetalleRutina oDetalle in detalle)
                {

                    if (codigos == "")
                        codigos = oDetalle.IdItem.Codigo;
                    else
                        codigos += ";" + oDetalle.IdItem.Codigo;                    
                }
                txtCodigosRutina.Text = codigos;
                txtCodigosRutina.UpdateAfterCallBack = true;

            

        }



        protected void ddlRutina_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlRutina.SelectedValue != "0")
                AgregarRutina();
        }





       
       
        protected void cvAnalisis_ServerValidate(object source, ServerValidateEventArgs args)
        {


        }

		 protected void cvValidacionInput_ServerValidate(object source, ServerValidateEventArgs args)
        {
            string[] bk = TxtDatosCargados.Value.Split(';');

            TxtDatosCargados.Value = TxtDatos.Value;

            string sDatos = "";

            string[] tabla = TxtDatos.Value.Split('@');

            for (int i = 0; i < tabla.Length - 1; i++)
            {
                string[] fila = tabla[i].Split('#');
                string codigo = fila[1].ToString();
                string nombre = fila[2].ToString();
                string muestra = fila[3].ToString();
                string conResultado = "false";

                //Cargo el valor del resultado para no perderlo si da error la validacion
                if (i < bk.Length && bk.Length > 1)
                {
                    string[] filaBk= bk[i].Split('#');
                    conResultado = filaBk[2].ToString();
                }

                if (sDatos == "")
                    sDatos = codigo + "#" + muestra  + "#" + conResultado;
                else
                    sDatos += ";" + codigo + "#" + muestra + "#" + conResultado;

            }

            TxtDatosCargados.Value = sDatos;

                if (!ValidarEliminarDeterminacionConAislamientos())
                {
                    TxtDatos.Value = "";
                    args.IsValid = false;
                    this.cvValidacionInput.ErrorMessage =
                        "No se puede eliminar una determinación que posee aislamientos asociados.";
                    return;
                }

                if (!ValidarSinMuestraDeterminacionConAislamientos())
                {
                    HFValidacionFallida.Value = "1"; //recarga TxtDatosCargados sin perder los check seleccionados
                    args.IsValid = false;
                    this.cvValidacionInput.ErrorMessage =
                    "No se puede marcar la determinación como Sin muestra porque tiene aislamientos registrados.";
                    return;
                }

            if (!VerificarAnalisisContenidos())
            {
                TxtDatos.Value = ""; 
                args.IsValid = false;

                return;
            }
            else
            {
                if ((TxtDatos.Value == "") || (TxtDatos.Value == "1###on@"))
                {

                    args.IsValid = false;
                    this.cvValidacionInput.ErrorMessage = "Debe completar al menos un análisis";
                    return;
                }
                
                else args.IsValid = true;            
            }

            
            //02.11.2026 Validamos que las determinaciones tildadas como "Sin Muestra" tengan la derivacion asociada como "Pendiente de derivar" (no esta en lote)
            //Caso contrario: Con derivación en gestión, se envia un mensaje que no puede marcarlas como "Sin Muestra"
            string codigoSinMuestra = ValidarDeterminacionSinMuestraConDerivacion();
            if (codigoSinMuestra == "") args.IsValid = true;
            else
            {
                HFValidacionFallida.Value = "1";
                args.IsValid = false;
                this.cvValidacionInput.ErrorMessage = "Codigo " + codigoSinMuestra + ": No se puede cambiar a sin muestra porque la determinación está en gestión de derivación";
                return;
            }

            //02.11.2026 Validamos que el codigo que se borro de la grilla no tenga una derivacion en gestion
            //Caso contrario: Con derivacion en gestion, mostramos el error no puede continuar
            string codigoEliminado = ValidarDeterminacionEliminarConDerivacion();
            if (codigoEliminado == "") args.IsValid = true;
            else
            {
                HFValidacionFallida.Value = "1";
                args.IsValid = false;
                this.cvValidacionInput.ErrorMessage = "Codigo " + codigoEliminado + ": No es posible eliminar. La determinación tiene una derivación vinculada";
                return;
            }
            
        }
        private string ValidarDeterminacionEliminarConDerivacion()
        {
            if (TxtDatosDerivacion.Value != "")
            {
                // 1. Obtener los registros actuales.
                string[] tablaActual = TxtDatos.Value.Split('@');

                HashSet<string> codigosActuales = new HashSet<string>();

                for (int i = 0; i < tablaActual.Length; i++)
                {
                    if (string.IsNullOrEmpty(tablaActual[i]))
                        continue;

                    string[] fila = tablaActual[i].Split('#');

                    if (fila.Length > 1 && !string.IsNullOrEmpty(fila[1]))
                        codigosActuales.Add(fila[1]);
                }

                // 2. Construir diccionario con los registros originales.
               
                Dictionary<string, string[]> detallesOriginalesDict = new Dictionary<string, string[]>();

                string[] registrosOriginales = TxtDatosTablaOriginal.Value.Split('@');

                for (int i = 0; i < registrosOriginales.Length; i++)
                {
                    if (string.IsNullOrEmpty(registrosOriginales[i]))
                        continue;

                    string[] datos = registrosOriginales[i].Split('#');

                    if (datos.Length > 1 && !string.IsNullOrEmpty(datos[1]))
                    {
                        if (!detallesOriginalesDict.ContainsKey(datos[1]))
                            detallesOriginalesDict.Add(datos[1], datos);
                    }
                }
                // 3. Detectar códigos eliminados.
                HashSet<string> codigosEliminados = new HashSet<string>();

                foreach (string codigo in detallesOriginalesDict.Keys)
                {
                    if (!codigosActuales.Contains(codigo))
                        codigosEliminados.Add(codigo);
                }

                if (codigosEliminados.Count == 0)
                    return "";

                // 4. Construir diccionario de derivaciones.
               
                Dictionary<string, string[]> derivacionesDict = new Dictionary<string, string[]>();

                string[] registrosDerivacion = TxtDatosDerivacion.Value.Split(';');

                for (int i = 0; i < registrosDerivacion.Length; i++)
                {
                    if (string.IsNullOrEmpty(registrosDerivacion[i]))
                        continue;

                    string[] datos = registrosDerivacion[i].Split('#');

                    if (datos.Length > 2 && !string.IsNullOrEmpty(datos[0]))
                    {
                        // Conservar el primer registro de cada código.
                        if (!derivacionesDict.ContainsKey(datos[0]))
                            derivacionesDict.Add(datos[0], datos);
                    }
                }
                // 5. Identificar cuáles eliminaciones deben recuperarse.
                System.Text.StringBuilder codigosRecuperados =
                    new System.Text.StringBuilder();

                foreach (string codigo in codigosEliminados)
                {
                    string[] derivacion;

                    if (derivacionesDict.TryGetValue(codigo, out derivacion))
                    {
                        int estadoDerivacion;

                        if (int.TryParse(derivacion[2], out estadoDerivacion) &&
                            estadoDerivacion > 0)
                        {
                            if (codigosRecuperados.Length > 0)
                                codigosRecuperados.Append(", ");

                            codigosRecuperados.Append(codigo);
                        }
                    }
                }

                if (codigosRecuperados.Length == 0)
                    return "";

                // 6. Reconstruir la tabla con los registros actuales.
                System.Text.StringBuilder tablaReconstruida =
                    new System.Text.StringBuilder();

                int indiceFila = 1;

                for (int i = 0; i < tablaActual.Length; i++)
                {
                    if (string.IsNullOrEmpty(tablaActual[i]))
                        continue;

                    string[] fila = tablaActual[i].Split('#');

                    if (fila.Length > 1 && !string.IsNullOrEmpty(fila[1]))
                    {
                        if (tablaReconstruida.Length > 0)
                            tablaReconstruida.Append("@");

                        fila[0] = indiceFila.ToString();

                        tablaReconstruida.Append(string.Join("#", fila));

                        indiceFila++;
                    }
                }

                // 7. Incorporar las determinaciones recuperadas.
                string[] codigosARecuperar = codigosRecuperados.ToString().Split(',');

                for (int i = 0; i < codigosARecuperar.Length; i++)
                {
                    string codigo = codigosARecuperar[i].Trim();
                    string[] detalleOriginal;

                    if (detallesOriginalesDict.TryGetValue(codigo, out detalleOriginal))
                    {
                        detalleOriginal = (string[])detalleOriginal.Clone();
                        detalleOriginal[0] = indiceFila.ToString();

                        if (tablaReconstruida.Length > 0)
                            tablaReconstruida.Append("@");

                        detalleOriginal[3] = detalleOriginal[3] == "Si" ? "false" : "true";

                        tablaReconstruida.Append(string.Join("#", detalleOriginal));

                        indiceFila++;
                    }
                }

                // 8. Agregar nuevamente la fila vacía final.
                if (tablaReconstruida.Length > 0)
                    tablaReconstruida.Append("@");

                tablaReconstruida.Append(indiceFila);
                tablaReconstruida.Append("###false#0@");

                TxtDatos.Value = tablaReconstruida.ToString();

                return codigosRecuperados.ToString();
            }

            return "";
        }

        private string ValidarDeterminacionSinMuestraConDerivacion() //Devuelve el codigo de la determinacion que no puede cambiar de estado
        {
            // Obtener los codigos de la grilla que se marcaron como "Sin Muestra"
            List<string> codigosVista = new List<string>();

            if (!string.IsNullOrEmpty(TxtDatosCargados.Value))
            {
                string[] registros = TxtDatosCargados.Value.Split(';');

                foreach (string registro in registros)
                {
                    if (!string.IsNullOrEmpty(registro))
                    {
                        string[] datos = registro.Split('#');

                        if (datos.Length > 0)
                        {
                            if (datos[1] == "true") //"S/Muestra": Esta marcado sin muestra
                                codigosVista.Add(datos[0]);
                        }
                    }
                }
            }

            // Construir diccionario de derivaciones.
            

            Dictionary<string, string[]> derivacionesDict = new Dictionary<string, string[]>();
            if (!string.IsNullOrEmpty(TxtDatosDerivacion.Value))
            {
                string[] registrosDerivacion = TxtDatosDerivacion.Value.Split(';');

                foreach (string registro in registrosDerivacion)
                {
                    if (!string.IsNullOrEmpty(registro))
                    {
                        string[] datos = registro.Split('#');
                        if (datos.Length > 2 && !string.IsNullOrEmpty(datos[0]))
                        {
                            // Mantener el primer registro de cada codigo, igual que GroupBy().First()
                            if (!derivacionesDict.ContainsKey(datos[0]))
                                derivacionesDict.Add(datos[0], datos);
                        }
                    }
                }
            }

            foreach (string codigo in codigosVista)
            {
                // Verificamos si el código existe en el diccionario de derivaciones
                if (derivacionesDict.ContainsKey(codigo))
                {
                    string[] datosDerivacion = derivacionesDict[codigo];

                    // Equivalente a: WHERE d.estado <> 0 (Estado 0: Pendiente de derivar)
                    // Asumimos que el índice 2 es el EstadoDerivacion
                    if (datosDerivacion.Length > 2 && datosDerivacion[2] != "0")
                    {
                        return codigo; // Retorna el primer código que cumple la condición
                    }
                }
            }


            return "";
        }

        private bool ValidarEliminarDeterminacionConAislamientos()
        {
            string IdProtocolo = Request["idProtocolo"].ToString();
            string sql = @"
        SELECT distinct I.codigo
        FROM LAB_ProtocoloGermen A with (nolock)
        INNER JOIN LAB_Item I with (nolock)
            ON A.idItem = I.idItem
        WHERE A.idProtocolo = @idProtocolo";

            using (SqlConnection cn = new SqlConnection(
                ConfigurationManager.ConnectionStrings["SIL_ReadOnly"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idProtocolo", IdProtocolo);

                    cn.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        string codigoAntibiograma = dr["codigo"].ToString();

                        // Tiene antibiograma pero ya no está seleccionado
                        if (!TxtDatos.Value.Contains(codigoAntibiograma + "#"))
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }
        private bool ValidarSinMuestraDeterminacionConAislamientos()
        {
            string IdProtocolo = Request["idProtocolo"].ToString();
            string sql = @"
                            SELECT distinct I.codigo
                            FROM LAB_ProtocoloGermen A with (nolock)
                            INNER JOIN LAB_Item I with (nolock)
                                ON A.idItem = I.idItem
                            WHERE A.idProtocolo = @idProtocolo";

            using (SqlConnection cn = new SqlConnection(
                ConfigurationManager.ConnectionStrings["SIL_ReadOnly"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@idProtocolo", IdProtocolo);

                    cn.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        string codigoAntibiograma = dr["codigo"].ToString();

                        string[] valor = TxtDatosCargados.Value.Split(';');
                        foreach (string registro in valor)
                        {
                            if (!string.IsNullOrEmpty(registro))
                            {
                                string[] datos = registro.Split('#');
                                if (datos.Length > 2 && 
                                    datos[0] == codigoAntibiograma && 
                                    datos[1] == "true")
                                    return false;

                            }
                        }
                    }
                }
            }

            return true;
        }
        //LAB-192: Bug análisis Repetidos en protocolos. No lo pasamos a produccion porque baja la perfomance del sistema. 

        //private bool VerificarAnalisisContenidos_LAB192()
        //{
        //    bool devolver = true;
        //    try
        //    {
        //        //Business.Data.Laboratorio.Protocolo oProtocolo = new Business.Data.Laboratorio.Protocolo();
        //        //oProtocolo = (Business.Data.Laboratorio.Protocolo)oProtocolo.Get(typeof(Business.Data.Laboratorio.Protocolo), int.Parse(Request["idProtocolo"].ToString()));

        //        string[] tabla = TxtDatos.Value.Split('@');
        //        string listaCodigo = "";
        //        var subItemsEnBD = new Dictionary<int, int>();

        //        for (int i = 0; i < tabla.Length - 1; i++)
        //        {
        //            string[] fila = tabla[i].Split('#');
        //            string codigo = fila[1].ToString();
        //            if (listaCodigo == "")
        //                listaCodigo = "'" + codigo + "'";
        //            else
        //                listaCodigo += ",'" + codigo + "'";

        //            // int i_idItemPractica = 0;
        //            if (codigo != "")
        //            {

        //                Item oItem = new Item();
        //                oItem = (Item)oItem.Get(typeof(Item), "Codigo", codigo, "Baja", false);
        //                //1- Si el idItem ya esta en DetalleProtocolo (para los casos de "Modifica" no verifico Analisis)
        //                if (Request["idProtocolo"] != null)//Caro: unifco instanciacion de protocolo cuando es modificacion 
        //                {
        //                    Business.Data.Laboratorio.Protocolo oRegistro = new Business.Data.Laboratorio.Protocolo();
        //                    oRegistro = (Business.Data.Laboratorio.Protocolo)oRegistro.Get(typeof(Business.Data.Laboratorio.Protocolo), int.Parse(Request["idProtocolo"].ToString()));

        //                    if ((oRegistro != null) && (oItem != null))
        //                    {
        //                        ISession m_session = NHibernateHttpModule.CurrentSession;
        //                        ICriteria crit = m_session.CreateCriteria(typeof(DetalleProtocolo));
        //                        crit.Add(Expression.Eq("IdItem", oItem));
        //                        crit.Add(Expression.Eq("IdProtocolo", oRegistro));
        //                        IList lista = crit.List();

        //                        if (lista.Count == 0)//no esta en la base
        //                        {
        //                            devolver = VerificaMuestrasAsociadas(codigo, oItem, tabla, subItemsEnBD);

        //                        }
        //                        else
        //                        {
        //                            foreach (DetalleProtocolo oDetalle in lista)
        //                            {
        //                                subItemsEnBD[oDetalle.IdSubItem.IdItem] = oDetalle.IdItem.IdItem;
        //                            }

        //                        }
        //                    }

        //                }
        //                else  // no es modificacion
        //                {
        //                    devolver = VerificaMuestrasAsociadas(codigo, oItem, tabla);
        //                }


        //            }/// if codigo
        //            if (!devolver) break;
        //        }

        //        if ((devolver) && (listaCodigo != ""))
        //        { devolver = VerificarAnalisisComplejosContenidos(listaCodigo); }

        //    }
        //    catch (Exception error)
        //    {
        //        this.cvValidacionInput.ErrorMessage = "Ha ocurrido un error. Verifique con el administrador del sistema";
        //        devolver = false;
        //    }
        //    return devolver;

        //}

        private bool VerificarAnalisisContenidos()
        {
            bool devolver = true;
            try
            {
                int i_idmuestra = 0;
                if (ddlMuestra.SelectedValue != "") i_idmuestra = int.Parse(ddlMuestra.SelectedValue);
                Business.Data.Laboratorio.Protocolo oProtocolo = new Business.Data.Laboratorio.Protocolo();
                oProtocolo = (Business.Data.Laboratorio.Protocolo)oProtocolo.Get(typeof(Business.Data.Laboratorio.Protocolo), int.Parse(Request["idProtocolo"].ToString()));

                string[] tabla = TxtDatos.Value.Split('@');
                string listaCodigo = "";

                for (int i = 0; i < tabla.Length - 1; i++)
                {
                    string[] fila = tabla[i].Split('#');
                    string codigo = fila[1].ToString();
                    if (listaCodigo == "")
                        listaCodigo = "'" + codigo + "'";
                    else
                        listaCodigo += ",'" + codigo + "'";

                    int i_idItemPractica = 0;
                    if (codigo != "")
                    {

                        Item oItem = new Item();
                        oItem = (Item)oItem.Get(typeof(Item), "Codigo", codigo, "Baja", false);
                        if (oItem.VerificaMuestrasAsociadas(i_idmuestra))
                        {

                            i_idItemPractica = oItem.IdItem;
                        for (int j = 0; j < tabla.Length - 1; j++)
                        {
                            string[] fila2 = tabla[j].Split('#');
                            string codigo2 = fila2[1].ToString();
                            if ((codigo2 != "") && (codigo != codigo2))
                            {
                                Item oItem2 = new Item();
                                oItem2 = (Item)oItem2.Get(typeof(Item), "Codigo", codigo2, "Baja", false);

                                ISession m_session = NHibernateHttpModule.CurrentSession;
                                ICriteria crit = m_session.CreateCriteria(typeof(PracticaDeterminacion));
                                crit.Add(Expression.Eq("IdItemPractica", oItem));
                                crit.Add(Expression.Eq("IdItemDeterminacion", oItem2.IdItem));
                                crit.Add(Expression.Eq("IdEfector", oProtocolo.IdEfector));
                                PracticaDeterminacion oGrupo = (PracticaDeterminacion)crit.UniqueResult();

                                if (oGrupo != null)
                                {

                                    this.cvValidacionInput.ErrorMessage = "Ha cargado análisis contenidos en otros. Verifique los códigos " + codigo + " y " + codigo2 + "!";
                                    devolver = false; break;

                                }

                            }
                        }////for  
                        }
                        else
                        {
                            this.cvValidacionInput.ErrorMessage = "Ha ingresado tipo de muestra que no corresponde con el codigo " + codigo + ". Verifique configuracion.";
                            devolver = false; break;

                        }
                    }/// if codigo
                    if (!devolver) break;
                }

                if ((devolver) && (listaCodigo != ""))
                { devolver = VerificarAnalisisComplejosContenidos(listaCodigo); }

            }
            catch (Exception error)
            {
                this.cvValidacionInput.ErrorMessage = "Ha ocurrido un error. Verifique con el administrador del sistema";
                devolver = false;
            }
            return devolver;

        }

        //LAB-192: Bug análisis Repetidos en protocolos. No lo pasamos a produccion porque baja la perfomance del sistema. 

        //private bool VerificaMuestrasAsociadas(string codigo, Item oItem, string[] tabla, Dictionary<int, int> itemsEnBD = null)
        //{
        //    bool devolver = true;

        //    // Para laboratorio general ddlMuestra no se carga con valores por eso se evalua que sea distinto de vacio 
        //    if (!string.IsNullOrEmpty(ddlMuestra.SelectedValue) &&  oItem.VerificaMuestrasAsociadas(int.Parse(ddlMuestra.SelectedValue)))
        //    {


        //        for (int j = 0; j < tabla.Length - 1; j++)

        //        {
        //            string[] fila2 = tabla[j].Split('#');
        //            string codigo2 = fila2[1].ToString();
        //            if ((codigo2 != "") && (codigo != codigo2))
        //            {
        //                Item oItem2 = new Item();
        //                oItem2 = (Item)oItem2.Get(typeof(Item), "Codigo", codigo2, "Baja", false);

        //                //MultiEfector: filtro por efector
        //                ISession m_session = NHibernateHttpModule.CurrentSession;
        //                ICriteria crit = m_session.CreateCriteria(typeof(PracticaDeterminacion));
        //                crit.Add(Expression.Eq("IdItemPractica", oItem));
        //                crit.Add(Expression.Eq("IdItemDeterminacion", oItem2.IdItem));
        //                crit.Add(Expression.Eq("IdEfector", oUser.IdEfector));
        //                PracticaDeterminacion oGrupo = (PracticaDeterminacion)crit.UniqueResult();



        //                if (oGrupo != null)
        //                {

        //                    this.cvValidacionInput.ErrorMessage = "Ha cargado análisis contenidos en otros. Verifique los códigos " + codigo + " y " + codigo2 + "!";
        //                    devolver = false; break;

        //                }

        //                // -*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*-*
        //                //Verifico que el codigo cargado tampoco este en mi lista de subItems de la base de datos!

        //                if (itemsEnBD != null)
        //                {
        //                    Item oItemExistente = new Item();
        //                    bool hayConflicto = false;
        //                    int itemExistente = 0;

        //                    m_session = NHibernateHttpModule.CurrentSession;
        //                    crit = m_session.CreateCriteria(typeof(PracticaDeterminacion));
        //                    crit.Add(Expression.Eq("IdItemPractica", oItem));
        //                    crit.Add(Expression.Eq("IdEfector", oUser.IdEfector));
        //                    IList detalle = crit.List();

        //                    if (detalle.Count > 0) //Es practica
        //                    {
        //                        foreach (PracticaDeterminacion item in detalle)
        //                        {
        //                            if (itemsEnBD.ContainsKey(item.IdItemDeterminacion))
        //                            {
        //                                itemExistente = itemsEnBD[item.IdItemDeterminacion];
        //                                hayConflicto = true; break;
        //                            }
        //                        }
        //                    }
        //                    else //es determinacion simple idItem=idSubitem
        //                    {
        //                        if (itemsEnBD.ContainsKey(oItem.IdItem))
        //                        {
        //                            itemExistente = itemsEnBD[oItem.IdItem];
        //                            hayConflicto = true;
        //                        }
        //                    }

        //                    if (hayConflicto)
        //                    {
        //                        string mensajeerror = "";
        //                        oItemExistente = (Item)oItemExistente.Get(typeof(Item), "IdItem", itemExistente);//, "Baja", false); //Caro: le saco la condicion de baja porque si fue grabado en la base y despues lo pusieron de baja no lo va a encontrar
        //                        if (oItemExistente != null)///Caro agrego control de que exista si no va a dar error al usarlo
        //                        {
        //                            mensajeerror =
        //                            "Ha cargado análisis contenidos en otros. Verifique los códigos " +
        //                            codigo + " y " + oItemExistente.Codigo + "!";

        //                        }
        //                        else
        //                            mensajeerror = "Ha cargado análisis contenidos en otros. Verifique los códigos ";

        //                        this.cvValidacionInput.ErrorMessage = mensajeerror;
        //                        devolver = false;
        //                    }

        //                }
        //            }

        //        }////for           
        //    }
        //    else
        //    {
        //        if (!string.IsNullOrEmpty(ddlMuestra.SelectedValue)) {
        //            this.cvValidacionInput.ErrorMessage = "Ha ingresado tipo de muestra que no corresponde con el codigo " + codigo + ". Verifique configuracion.";
        //            devolver = false; //break;
        //        }
        //    }

        //    return devolver;
        //}
        private bool HayCambiosDeterminaciones()
        {
            string antes = TxtDatosTablaOriginal.Value;
            string despues = TxtDatos.Value;

            Dictionary<string, string> originales =
                new Dictionary<string, string>();

            // 1. Determinaciones originales.
            foreach (string registro in antes.Split('@'))
            {
                if (string.IsNullOrWhiteSpace(registro))
                    continue;

                string[] datos = registro.Split('#');

                // Formato: nro#codigo#nombre#TrajoMuestra#estado
                if (datos.Length < 5 || string.IsNullOrWhiteSpace(datos[1]))
                    continue;

                string codigo = datos[1].Trim();

                // Si = false / No = true
                string valor = datos[3].Trim().Equals(
                    "Si", StringComparison.OrdinalIgnoreCase)
                    ? "false" : "true";

                originales[codigo] = valor;
            }

            // 2. Determinaciones actuales.
            Dictionary<string, string> actuales =
                new Dictionary<string, string>();

            foreach (string registro in despues.Split('@'))
            {
                if (string.IsNullOrWhiteSpace(registro))
                    continue;

                string[] datos = registro.Split('#');

                // Ignorar filas sin código, por ejemplo: 5###false#0
                if (datos.Length < 5 || string.IsNullOrWhiteSpace(datos[1]))
                    continue;

                string codigo = datos[1].Trim();
                string valor = datos[3].Trim().ToLowerInvariant();

                actuales[codigo] = valor;
            }

            // 3. Detectar determinaciones agregadas o eliminadas.
            if (originales.Count != actuales.Count)
                return true;

            // 4. Comparar código y TrajoMuestra.
            foreach (KeyValuePair<string, string> item in originales)
            {
                string valorActual;

                if (!actuales.TryGetValue(item.Key, out valorActual))
                    return true;

                if (item.Value != valorActual)
                    return true;
            }

            return false;
        }
        private bool VerificarAnalisisComplejosContenidos(string listaCodigo)
        { ///Este es un segundo nivel de validacion en donde los analisis contenidos no estan directamente sino en diagramas
            Business.Data.Laboratorio.Protocolo oProtocolo = new Business.Data.Laboratorio.Protocolo();
            oProtocolo = (Business.Data.Laboratorio.Protocolo)oProtocolo.Get(typeof(Business.Data.Laboratorio.Protocolo), int.Parse(Request["idProtocolo"].ToString()));

            bool devolver = true;
            string m_ssql = "SELECT  distinct PD.idItemDeterminacion, I.codigo" +
                            " FROM         LAB_PracticaDeterminacion AS PD with (nolock) " +
                            " INNER JOIN   LAB_Item AS I with (nolock) ON PD.idItemPractica = I.idItem " +
                            " WHERE     I.codigo IN (" + listaCodigo + ") AND (I.baja = 0)" +
                            " and PD.idEfector= "+ oProtocolo.IdEfector.IdEfector.ToString()+" ORDER BY PD.idItemDeterminacion ";

            //NHibernate.Cfg.Configuration oConf = new NHibernate.Cfg.Configuration();
            //String strconn = oConf.GetProperty("hibernate.connection.connection_string");
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["SIL_ReadOnly"].ConnectionString); ///Performance: conexion de solo lectura
            SqlDataAdapter da = new SqlDataAdapter(m_ssql,  conn);
            DataSet ds = new DataSet();
            da.Fill(ds);

            string itempivot = "";
            string codigopivot = "";
            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                if (ds.Tables[0].Rows[i][0].ToString() == itempivot)
                {
                    devolver = false;
                    cvValidacionInput.ErrorMessage = "Ha cargado análisis contenidos en otros. Verifique los códigos " + codigopivot + " y " + ds.Tables[0].Rows[i][1].ToString() + "!";
                    break;
                }
                codigopivot = ds.Tables[0].Rows[i][1].ToString();
                itempivot = ds.Tables[0].Rows[i][0].ToString();
            }
            return devolver;

        }
    }


   

}

