using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAM_PruebasUnitarias
{
    public class Jugador
    {
        private string nombre;
        private int vida;
        private double oro;
        private bool npc;
        private int resistencia;

        public Jugador()
        {
            this.nombre = "Desconocido";
            this.vida = 100;
            this.oro = 0;
            this.npc = false;
            this.resistencia = 50;
        }

        public Jugador(string nombre)
        {
            if (nombre == null)
                throw new NullReferenceException("El nombre no puede ser null");

            this.nombre = nombre;
            this.vida = 100;
            this.oro = 0;
            this.npc = false;
            this.resistencia = 50;
        }

        public string GetNombre() => nombre;
        public int GetVida() => vida;
        public double GetOro() => oro;
        public bool GetNpc() => npc;
        public int GetResistencia() => resistencia;


        public void CambiarNombre(string nuevoNombre)
        {
            if (nuevoNombre == null)
                throw new NullReferenceException("El nombre no puede ser null");

            nombre = nuevoNombre;
        }

        public void AnyadirOro(int cantidad)
        {
            oro += cantidad;
        }

        public void QuitarOro(int cantidad)
        {
            if (cantidad > oro)
                throw new ArgumentOutOfRangeException("No hay suficiente oro");

            oro -= cantidad;
        }

        public void AsignarNPC()
        {
            npc = true;
        }

        public void DesasignarNPC()
        {
            npc = false;
        }

        public void AnyadirResistencia()
        {
            if (npc)
                throw new InvalidOperationException("Error de resistencia, este personaje es un npc");

            resistencia += 10;
        }

        public void QuitarResistencia()
        {
            if (resistencia <= 0)
                throw new ArgumentOutOfRangeException("La resistencia no puede ser menor o igual a 0");

            resistencia -= 10;
        }

        public void QuitarVida(int cantidad)
        {
            vida -= cantidad;
        }
    }

}
