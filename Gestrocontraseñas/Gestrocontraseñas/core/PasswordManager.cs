using System;
using System.Linq;

namespace Gestrocontraseñas.core
{
    public class PasswordManager
    {
        // Campos privados con prefijo estándar de industria
        private int _longitud;
        private string _password;

        // Conjuntos de caracteres definidos como constantes para mayor claridad
        private const string MAYUS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string MINUS = "abcdefghijklmnopqrstuvwxyz";
        private const string NUMS = "0123456789";
        private const string ALFABETO = MAYUS + MINUS + NUMS;

        // --- CONSTRUCTORES ---

        // Constructor por defecto: Invoca al constructor principal usando ': this'
        public PasswordManager() : this(8)
        {
        }

        // Constructor con parámetro: Asigna longitud y dispara la generación
        public PasswordManager(int longitud)
        {
            _longitud = longitud;
            GenerarPassword();
        }

        // --- PROPIEDADES (Getters y Setters) ---

        public string Contraseña => _password;

        public int Longitud
        {
            get => _longitud;
            set => _longitud = value;
        }

        // --- MÉTODOS DE LÓGICA ---

        /// <summary>
        /// Genera una nueva cadena aleatoria basada en la longitud actual.
        /// </summary>
        public void GenerarPassword()
        {
            Random azar = new Random();
            char[] buffer = new char[_longitud];

            for (int i = 0; i < _longitud; i++)
            {
                // Selección aleatoria indexada
                buffer[i] = ALFABETO[azar.Next(ALFABETO.Length)];
            }

            _password = new string(buffer);
        }

        /// <summary>
        /// Evalúa la fuerza según: >2 Mayus, >1 Minus, >5 Números.
        /// </summary>
        public bool EsFuerte()
        {
            if (string.IsNullOrEmpty(_password)) return false;

            int cuentaMayus = 0;
            int cuentaMinus = 0;
            int cuentaNums = 0;

            // Análisis mediante ciclo foreach (alternativa a LINQ para variar el estilo)
            foreach (char c in _password)
            {
                if (char.IsUpper(c)) cuentaMayus++;
                else if (char.IsLower(c)) cuentaMinus++;
                else if (char.IsDigit(c)) cuentaNums++;
            }

            return cuentaMayus > 2 && cuentaMinus > 1 && cuentaNums > 5;
        }
    }
}