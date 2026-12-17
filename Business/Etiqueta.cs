using System;



using System.Drawing;
using System.Drawing.Printing;
using System.Collections;
using Business.Data.Laboratorio;
using ZXing;
using ZXing.Common;
using System.Drawing.Drawing2D;

namespace Business
{


    public class Etiqueta
    {
        ArrayList headerLines = new ArrayList();
        ArrayList subHeaderLines = new ArrayList();
        ArrayList subHeaderLinesNegrita = new ArrayList();
        ArrayList subCodigoBarras = new ArrayList();
        ArrayList totales = new ArrayList();
        ArrayList footerLines = new ArrayList();
        private Image headerImage = null;
        private string fuenteCodigoBarras = "";
        int count = 1;
        private float margenDerecho = 0;
        int maxChar = 35;
        int maxCharDescription = 20;

        int imageHeight = 0;

        float leftMargin = 2;//2;///estaba en 20--Cambio para centenario=20, para los demas es 2
        float leftMarginSdaEtiqueta = 61;
        float topMargin = 1; //estaba en 2

        string fontName = "Arial";
        string tipoEtiqueta = null;
        
        int fontSize =7;///estaba en 7
        int fontSizeSubLinea = 7;///estaba en 7
        int fontSizeCodigoBarras = 10; //10 para heller 14; // 16; //estaba en 16 Cambio para plottier

        Font printFont = null;
        Font printFontPequeño = null;
        Font printFontSubLinea = null;
        Font printFontSubLineaPequeño = null;
        Font printFontCodigoBarras = null;
        Font printFontCodigoBarrasPequeño = null;
        SolidBrush myBrush = new SolidBrush(Color.Black);

        Graphics gfx = null;

        string line = null;

       
        public Image HeaderImage
        {
            get { return headerImage; }
            set { if (headerImage != value) headerImage = value; }
        }

        public int MaxChar
        {
            get { return maxChar; }
            set { if (value != maxChar) maxChar = value; }
        }

        public int MaxCharDescription
        {
            get { return maxCharDescription; }
            set { if (value != maxCharDescription) maxCharDescription = value; }
        }

        public int FontSize
        {
            get { return fontSize; }
            set { if (value != fontSize) fontSize = value; }
        }

      

        public int FontSizeCodigoBarras
        {
            get { return fontSizeCodigoBarras; }
            set { if (value != fontSizeCodigoBarras) fontSizeCodigoBarras = value; }
        }
        public string FontName
        {
            get { return fontName; }
            set { if (value != fontName) fontName = value; }
        }
  public string TipoEtiqueta
        {
            get { return tipoEtiqueta; }
            set { if (value != tipoEtiqueta) tipoEtiqueta = value; }
        }
        public void AddHeaderLine(string line)
        {
            headerLines.Add(line);
        }
        private BitMatrix GenerarCode128(string texto)
        {
            var writer = new ZXing.OneD.Code128Writer();

            var hints = new System.Collections.Generic
                .Dictionary<EncodeHintType, object>();

            hints.Add(EncodeHintType.MARGIN, 0);

            return writer.encode(
                texto,
                BarcodeFormat.CODE_128,
                1,
                1,
                hints);
        }
        //private Bitmap GenerarCode128(string texto)
        //{
        //    ZXing.BarcodeWriter writer = new ZXing.BarcodeWriter();

        //    writer.Format = BarcodeFormat.CODE_128;

        //    writer.Options = new EncodingOptions
        //    {
        //        Width = 400,
        //        Height = 100,
        //        Margin = 10,
        //        PureBarcode = true
        //    };

        //    return writer.Write(texto);
        //}
        public void AddSubHeaderLine(string line)
        {
            subHeaderLines.Add(line.TrimStart());
        }
        public void AddSubHeaderLineNegrita(string line)
        {
            subHeaderLinesNegrita.Add(line.ToUpper());
        }
        public void AddCodigoBarras(string line, string fuenteBarCode)
        {
            switch (fuenteBarCode)
            {
                case "Code128":
                    line = line.Replace("*", "");
                    break;

                case "Code39 Mediana": line = "*" + line + "*"; break;
                //case "Code39": line = "*" + line + "*"; break;
                case "CCode39": line = "*" + line + "*"; break;
                case "Ccode39M43":
                    {
                        string cVerificador = ValidateMod43(line);
                     line = "*" + line  + cVerificador + "*"; break;
                }
            }
            subCodigoBarras.Add(line);
        }


        //public void AddItem(string cantidad, string item, string price)
        //{
        //    OrderItem newItem = new OrderItem('?');
        //    items.Add(newItem.GenerateItem(cantidad, item, price));
        //}

        //public void AddTotal(string name, string price)
        //{
        //    OrderTotal newTotal = new OrderTotal('?');
        //    totales.Add(newTotal.GenerateTotal(name, price));
        //}

        public void AddFooterLine(string line)
        {
            footerLines.Add(line);
        }

        private string AlignRightText(int lenght)
        {
            string espacios = "";
            int spaces = maxChar - lenght;
            for (int x = 0; x < spaces; x++)
                espacios += " ";
            return espacios;
        }

        private string DottedLine()
        {
            string dotted = "";
            for (int x = 0; x < maxChar; x++)
                dotted += "=";
            return dotted;
        }

        public bool PrinterExists(string impresora)
        {
            foreach (String strPrinter in PrinterSettings.InstalledPrinters)
            {
                if (impresora == strPrinter)
                    return true;
            }
            return false;
        }

        public void PrintTicket(string impresora, string fuenteBarCode)
        {
            printFont = new Font(fontName, fontSize, FontStyle.Bold);
            printFontPequeño = new Font(fontName, 5, FontStyle.Bold);
            //fuenteBarCode ="CCode39";
            //tipoEtiqueta = "8x2.5";
            fuenteCodigoBarras = fuenteBarCode; // PrintTicket
            printFontCodigoBarras = new Font(fuenteBarCode, fontSizeCodigoBarras, FontStyle.Regular);
            printFontCodigoBarrasPequeño = new Font(fuenteBarCode, 10, FontStyle.Regular);

            printFontSubLinea = new Font(fontName, fontSizeSubLinea, FontStyle.Regular);
            printFontSubLineaPequeño = new Font(fontName, 5, FontStyle.Regular);

            PrintDocument pr = new PrintDocument();
            pr.PrinterSettings.PrinterName = impresora;
            pr.PrintPage += new PrintPageEventHandler(pr_PrintPage);
            pr.Print();
        }

        private string ValidateMod43(string barcode)
        {
            int subtotal = 0;
            const string charSet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ-. $/+%";

            foreach (char c in barcode)

                subtotal += charSet.IndexOf(c);

            return charSet[subtotal % 43].ToString();

        }

        private void pr_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            gfx = e.Graphics;
            gfx.TranslateTransform(margenDerecho, 0);
            //    DrawImage();
            DrawHeader();
            DrawSubHeader();
            DrawSubHeaderNegrita();
            DrawCodigoBarras();
                      //DrawItems();
           // DrawTotales();
            DrawFooter();

            //if (headerImage != null)
            //{
            //    HeaderImage.Dispose();
            //    headerImage.Dispose();
            //}
        }

        public void PrintTicket2(string equipo, string fuente, string tipoEtiqueta ,float margen)
        {
            margenDerecho = margen;
            printFont = new Font(fontName, fontSize, FontStyle.Bold);
            printFontPequeño = new Font(fontName, 5, FontStyle.Bold);
            //fuenteBarCode ="Code39";
            //tipoEtiqueta = "8x2.5";
            fuenteCodigoBarras = fuente; // PrintTicket2
            printFontCodigoBarras = new Font(fuente, fontSizeCodigoBarras, FontStyle.Regular);
            printFontCodigoBarrasPequeño = new Font(fuente, 10, FontStyle.Regular);

            printFontSubLinea = new Font(fontName, fontSizeSubLinea, FontStyle.Regular);
            printFontSubLineaPequeño = new Font(fontName, 5, FontStyle.Regular);
 
            PrintDocument pr = new PrintDocument();
            pr.PrinterSettings.PrinterName = equipo;
            pr.PrintPage += new PrintPageEventHandler(pr_PrintPage);
            pr.Print();
            
        }

      

        private void DrawSubHeaderNegrita()
        {
            
            foreach (string header in subHeaderLinesNegrita)
            {
                Font printFont_Area= new Font(fontName, 6, FontStyle.Bold);
                line = header;
                gfx.DrawString(line, printFont_Area, myBrush, leftMargin, YPosition(topMargin), new StringFormat());

                count++;
                //  }
            }
            //DrawEspacio();
        }

        private float YPosition(float topMargin)
        {
            return topMargin + (count *  printFontSubLinea.GetHeight(gfx) + imageHeight);
            if (topMargin==float.Parse("-1")) return 0;
            //return topMargin + (count * float.Parse("8.5") + imageHeight);
        }

        private void DrawImage()
        {
            
            if (headerImage != null)
            {
                try
                {
                    gfx.DrawImage(headerImage, new Point((int)leftMargin, (int)YPosition(1)));
                    double height = ((double)headerImage.Height / 58) * 15;
                    imageHeight = (int)Math.Round(height) + 3;
                }
                catch (Exception)
                {
                }
            }
        }

        private void DrawHeader()
        {
            
            foreach (string header in headerLines)
            {

                  line = header;
                if (TipoEtiqueta != "8x2.5")
                { 
                    if (header.Length > 20) line = header.Substring(0, 19);
                }



                /// linea de primera etiqueta
                gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(topMargin), new StringFormat());

                /// linea de segunda etiqueta
                if (TipoEtiqueta == "8x2.5")
                {
                
                    if (line.Length > 15)
                        gfx.DrawString(line.Substring(0, 15), printFontPequeño, myBrush, leftMarginSdaEtiqueta, YPosition(topMargin), new StringFormat());
                    else
                        gfx.DrawString(line, printFontPequeño, myBrush, leftMarginSdaEtiqueta, YPosition(topMargin), new StringFormat());
                }

                count++;
            }
         //   DrawEspacio();
        }


        private void DrawSubHeader()
        {
            
            foreach (string header in subHeaderLines)
            {

                if (header.Length > 35) line = header.Substring(0, 34);
                else line = header;

                    gfx.DrawString(line, printFontSubLinea, myBrush, leftMargin, YPosition(topMargin), new StringFormat());

                if (TipoEtiqueta == "8x2.5")
                
                        gfx.DrawString(line , printFontSubLineaPequeño, myBrush, leftMarginSdaEtiqueta, YPosition(topMargin), new StringFormat());
                
                count++;
              //  }
            }
            //DrawEspacio();
        }

        private void DrawCodigoBarras()
        {
            foreach (string subHeader in subCodigoBarras)
            {
                line = subHeader;

                if (fuenteCodigoBarras == "Code128")
                {
                    float x = leftMargin;
                    float y = YPosition(2);

                    float ancho = 40f;
                    float alto = 10f;

                    DibujarCode128(
                        line,
                        x,
                        y,
                        ancho,
                        alto);

                    if (TipoEtiqueta == "8x2.5")
                    {
                        DibujarCode128(
                            line,
                            leftMarginSdaEtiqueta,
                            y,
                            35f,
                            alto);
                    }
                }
                else
                {
                    gfx.DrawString(
                        line,
                        printFontCodigoBarras,
                        myBrush,
                        leftMargin,
                        YPosition(2),
                        new StringFormat());

                    if (TipoEtiqueta == "8x2.5")
                    {
                        gfx.DrawString(
                            line,
                            printFontCodigoBarrasPequeño,
                            myBrush,
                            leftMarginSdaEtiqueta,
                            YPosition(2),
                            new StringFormat());
                    }
                }

                count++;
            }
        }


        private void DibujarCode128(
    string texto,
    float x,
    float y,
    float anchoDisponible,
    float alto)
        {
            BitMatrix matriz = GenerarCode128(texto);

            // Parámetros generales del Code128.
            float anchoModulo = 0.25f;
            int margenModulos = 10;

            int cantidadModulos = matriz.Width;

            int totalModulos =
                cantidadModulos + margenModulos * 2;

            float anchoTotal = totalModulos * anchoModulo;

            // Ajustar solamente si supera el espacio disponible.
            if (anchoTotal > anchoDisponible)
            {
                anchoModulo = anchoDisponible / totalModulos;
                anchoTotal = totalModulos * anchoModulo;
            }

            // Centrar dentro del espacio disponible.
            float inicioX =
                x + (anchoDisponible - anchoTotal) / 2;

            float inicioBarras =
                inicioX + margenModulos * anchoModulo;

            GraphicsState estado = gfx.Save();

            try
            {
                gfx.SmoothingMode = SmoothingMode.None;
                gfx.PixelOffsetMode = PixelOffsetMode.None;

                // Fondo blanco.
                gfx.FillRectangle(
                    Brushes.White,
                    inicioX,
                    y,
                    anchoTotal,
                    alto);

                // Dibujar las barras negras.
                int i = 0;

                while (i < cantidadModulos)
                {
                    if (!matriz[i, 0])
                    {
                        i++;
                        continue;
                    }

                    int inicio = i;

                    while (i < cantidadModulos && matriz[i, 0])
                    {
                        i++;
                    }

                    gfx.FillRectangle(
                        Brushes.Black,
                        inicioBarras + inicio * anchoModulo,
                        y,
                        (i - inicio) * anchoModulo,
                        alto);
                }
            }
            finally
            {
                gfx.Restore(estado);
            }

            // Información para las pruebas.
            System.Diagnostics.Debug.WriteLine(
                "Codigo: " + texto +
                " | Modulos: " + cantidadModulos +
                " | Ancho modulo: " +
                anchoModulo.ToString("0.000") + " mm" +
                " | Ancho barras: " +
                (cantidadModulos * anchoModulo).ToString("0.00") +
                " mm" +
                " | Ancho total: " +
                anchoTotal.ToString("0.00") + " mm");

            if (anchoModulo < 0.25f)
            {
                System.Diagnostics.Debug.WriteLine(
                    "ADVERTENCIA: Codigo reducido por falta de espacio.");
            }
        }
        //private void DrawCodigoBarras()
        //{
        //    foreach (string subHeader in subCodigoBarras)
        //    {
        //        line = subHeader;

        //        if (fuenteCodigoBarras == "Code128")
        //        {
        //            using (Bitmap codigo = GenerarCode128(line))
        //            {
        //                float x = leftMargin;
        //                float y = YPosition(2);

        //                float ancho = 35;
        //                float alto = 10;

        //                gfx.DrawImage(codigo, x, y, ancho, alto);

        //                if (TipoEtiqueta == "8x2.5")
        //                {
        //                    gfx.DrawImage(
        //                        codigo,
        //                        leftMarginSdaEtiqueta,
        //                        y,
        //                        ancho,
        //                        alto);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            gfx.DrawString(
        //                line,
        //                printFontCodigoBarras,
        //                myBrush,
        //                leftMargin,
        //                YPosition(2),
        //                new StringFormat());

        //            if (TipoEtiqueta == "8x2.5")
        //            {
        //                gfx.DrawString(
        //                    line,
        //                    printFontCodigoBarrasPequeño,
        //                    myBrush,
        //                    leftMarginSdaEtiqueta,
        //                    YPosition(2),
        //                    new StringFormat());
        //            }
        //        }

        //        count++;
        //    }
        //}
        private void DrawCodigoBarras_old()
        {
            
            foreach (string subHeader in subCodigoBarras)
            {
                
                    line = subHeader;

                    gfx.DrawString(line, printFontCodigoBarras, myBrush, leftMargin, YPosition(2), new StringFormat());

           


                if (TipoEtiqueta == "8x2.5")
                    gfx.DrawString(line, printFontCodigoBarrasPequeño, myBrush, leftMarginSdaEtiqueta, YPosition(2), new StringFormat());

                count++;
                
            }
            //DrawEspacio();
        }

        


     
        private void DrawFooter()
        {
            
            foreach (string footer in footerLines)
            {
               



                line = footer;
                Font printFont_Numero = new Font("Verdana", 8, FontStyle.Bold );
                Font printFont_NumeroPequeño = new Font("Verdana", 7, FontStyle.Bold);

                string[] datoscortados = line.Split('-');
                string lineachiquita = datoscortados[0];

                if (TipoEtiqueta == "5x2.5")
                {
                    ///gfx.DrawString(line, printFont_Numero, myBrush, leftMargin + 40, 5, new StringFormat(StringFormatFlags.DirectionVertical));
                    gfx.DrawString(lineachiquita, printFont_Numero, myBrush, leftMargin + 41, 3, new StringFormat(StringFormatFlags.DirectionVertical));
                    // gfx.DrawString(line, printFont_Numero, myBrush, leftMargin+12, 24, new StringFormat(StringFormatFlags.DirectionRightToLeft)); //cambio plottier numero abajo

                }
                else
                {
                   
                    gfx.DrawString(lineachiquita, printFont_Numero, myBrush, leftMargin + 48, 4, new StringFormat(StringFormatFlags.DirectionVertical));
                    // gfx.DrawString(line, printFont_Numero, myBrush, leftMargin +30, 10 );
                }
                if (TipoEtiqueta == "8x2.5")
                {
                   
                 //   string[] datoscortados = line.Split('-');
                 //string lineachiquita=datoscortados[0];

                    /// funcion segun si cambia de milenio                
                    //int numero = int.Parse(lineachiquita);
                    //int millares = numero / 1000;
                    //if ((millares % 2) == 0) // es par
                        printFont_NumeroPequeño = new Font("Verdana", 7, FontStyle.Bold);
                    //else


                    //{// es impar
                    //    printFont_NumeroPequeño = new Font("Verdana", 7, FontStyle.Italic);

                    //    //printFont_NumeroPequeño = new Font("Verdana", 7, FontStyle.Regular);
                    //}

                    /// //////

                    //gfx.DrawString(lineachiquita, printFont_NumeroPequeño, myBrush, leftMarginSdaEtiqueta, 22, new StringFormat());
                    //gfx.DrawString(lineachiquita, printFont_NumeroPequeño, myBrush, leftMarginSdaEtiqueta, 10, new StringFormat());
                    gfx.DrawString(line, printFont_NumeroPequeño, myBrush, leftMarginSdaEtiqueta, 10, new StringFormat());
                }
                count++;
              
            }
       //     leftMargin = 0;
           // DrawEspacio();
        }

        private void DrawEspacio()
        {
            
            line = "";
            Font printFontLineaEspacio = new Font(fontName, 1, FontStyle.Regular);
            gfx.DrawString(line, printFontLineaEspacio, myBrush, leftMargin, YPosition(1), new StringFormat());

            count++;
        }

       
    }

 
   
}