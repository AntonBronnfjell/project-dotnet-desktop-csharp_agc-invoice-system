using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace facturaAGC
{
    class classFactura
    {
        public double iva, subtotal, total;
        public string Calcular(int cantidad, string descripcion, double precio, double comision)
        {
            double costo = cantidad * precio;
            subtotal = costo + (costo * comision);
            iva = subtotal * .085;
            total = subtotal + iva;
            return string.Format("El costo fue '${0}', con un subtotal de '${1}' con comision del '{2}%' e IVA (8.5%) con '${3}' siendo el total de '${4}'.", costo, subtotal, comision, iva, total);
        }
    }
}
