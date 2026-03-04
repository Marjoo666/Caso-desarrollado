using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Caso_desarrollado
{
    public class Factura
    {
        //DECLARACION DE ATRIBUTOS PRIVADOS
        private int _numFactura;
        private DateTime _FechaFact;
        private double _montoFact;

        static private double acumulado;
        static private int n;

        //METODO CONSTRUCTOR CON PARAMETROS
        public Factura(int numFactura, DateTime FechaFact, double montoFact)
        {
            this._numFactura = numFactura;
            this._FechaFact = FechaFact;
            this._montoFact = montoFact;
            acumulado += montoFact;
            n++;
        }

        //METODO GETS
        public int numFactura
        {
            get { return _numFactura; }
        }

        public DateTime fechaFact
        {
            get { return _FechaFact;  }
        }

        public double montoFact
        {
            get { return _montoFact;  }
        }

        public int totalfacturas()
        { return n; }

        public double calculaTotalSubtotal()
        { return acumulado; }

        public double calculaComision()
        { return 0.12 * calculaTotalSubtotal(); }
    }

}
