using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{
    // Los dos puntos ":" significan HERENCIA
    // Trabajador hereda todo lo que tiene Persona (el nombre y su propiedad)
    // No necesitamos volver a escribir el nombre aquí, ya lo "heredamos"
    public class Trabajador : Persona
    {
        // Atributos privados propios del trabajador
        private int horasTrabajadas;
        private int categoria; // será 1, 2, 3 o 4

        // Propiedad para las horas
        public int HorasTrabajadas
        {
            get { return horasTrabajadas; }
            set { horasTrabajadas = value; }
        }

        // Propiedad para la categoría
        public int Categoria
        {
            get { return categoria; }
            set { categoria = value; }
        }

        // Constructor de Trabajador
        // Recibe nombre, horas y categoría
        // ": base(nombre)" significa que le pasa el nombre al constructor de Persona
        // porque Persona es quien sabe guardar el nombre
        public Trabajador(string nombre, int horas, int cat) : base(nombre)
        {
            this.horasTrabajadas = horas;
            this.categoria = cat;
        }

        // Este método devuelve cuánto vale la hora según la categoría
        // Si es categoría 1 → $40.000, categoría 2 → $30.000, etc.
        public int ObtenerValorHora()
        {
            if (categoria == 1) return 40000;
            else if (categoria == 2) return 30000;
            else if (categoria == 3) return 25000;
            else return 20000; // esta es la categoria 4
        }

        // Salario bruto = horas trabajadas × valor de la hora
        // Es lo que gana ANTES de descuentos
        public double CalcularSalarioBruto()
        {
            return horasTrabajadas * ObtenerValorHora();
        }

        // El impuesto solo aplica si el salario bruto es mayor o igual a $100.000
        // En ese caso es el 5% del salario bruto
        // Si gana menos de $100.000 no paga impuesto (retorna 0)
        public double CalcularImpuesto()
        {
            double bruto = CalcularSalarioBruto();
            if (bruto >= 100000)
                return bruto * 0.05;
            else
                return 0;
        }

        // La seguridad social siempre es el 3%, sin importar el salario
        public double CalcularSeguridadSocial()
        {
            return CalcularSalarioBruto() * 0.03;
        }

        // El salario neto es lo que realmente recibe el trabajador después de descuentos
        // Si gana >= $100.000: se le descuenta impuesto + seguridad social
        // Si gana < $100.000: se le descuenta solo seguridad social pero se le suma $80.000 de auxilio
        public double CalcularSalarioNeto()
        {
            double bruto = CalcularSalarioBruto();
            double impuesto = CalcularImpuesto();
            double segSocial = CalcularSeguridadSocial();

            if (bruto < 100000)
                return bruto - segSocial + 80000;
            else
                return bruto - impuesto - segSocial;
        }
    }
}
