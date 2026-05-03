namespace DAM_PruebasUnitarias
{
    [TestClass]
    public sealed class TestJugador
    {
        [TestMethod]
        public void CrearJugador_NombreAsh_SeAsignaCorrectamente()
        {
            Jugador j = new Jugador("Ash");
            Assert.AreEqual("Ash", j.GetNombre());
        }

        [TestMethod]
        public void AnyadirOro_IncrementaCorrectamente()
        {
            Jugador j = new Jugador("Ash");
            j.AnyadirOro(50);
            Assert.AreEqual(50, j.GetOro());
        }

        [TestMethod]
        public void QuitarVida_DisminuyeCorrectamente()
        {
            Jugador j = new Jugador("Ash");
            j.QuitarVida(20);
            Assert.AreEqual(80, j.GetVida());
        }

        [TestMethod]
        public void NPC_InicialmenteEsFalse()
        {
            Jugador j = new Jugador("Ash");
            Assert.IsFalse(j.GetNpc());
        }

        [TestMethod]
        public void AsignarNPC_CambiaATrue()
        {
            Jugador j = new Jugador("Ash");
            j.AsignarNPC();
            Assert.IsTrue(j.GetNpc());
        }

        [TestMethod]
        public void AsignarYDesasignarNPC_VuelveAFalse()
        {
            Jugador j = new Jugador("Ash");
            j.AsignarNPC();
            j.DesasignarNPC();
            Assert.IsFalse(j.GetNpc());
        }

        [TestMethod]
        public void QuitarMasOroDelDisponible_LanzaExcepcion()
        {
            Jugador j = new Jugador("Ash");
            j.AnyadirOro(10);

            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
            {
                j.QuitarOro(50);
            });
        }

        [TestMethod]
        public void QuitarResistenciaSinPosibilidad_LanzaExcepcion()
        {
            Jugador j = new Jugador("Ash");

            for (int i = 0; i < 6; i++)
            {
                try
                {
                    j.QuitarResistencia();
                }
                catch
                {
                    break;
                }
            }

            Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
            {
                j.QuitarResistencia();
            });
        }

        [TestMethod]
        public void CambiarNombreANull_LanzaExcepcion()
        {
            Jugador j = new Jugador("Ash");

            Assert.ThrowsException<NullReferenceException>(() =>
            {
                j.CambiarNombre(null);
            });
        }

        [TestMethod]
        public void CrearJugadorNombreNull_LanzaExcepcion()
        {
            Assert.ThrowsException<NullReferenceException>(() =>
            {
                Jugador j = new Jugador(null);
            });
        }

        [TestMethod]
        public void NPCTrue_AnyadirResistencia_LanzaExcepcion()
        {
            Jugador j = new Jugador("Ash");
            j.AsignarNPC();

            var ex = Assert.ThrowsException<InvalidOperationException>(() =>
            {
                j.AnyadirResistencia();
            });

            Assert.AreEqual("Error de resistencia, este personaje es un npc", ex.Message);
        }
    }

}
