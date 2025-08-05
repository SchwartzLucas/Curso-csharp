using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioConjuntos.Entities {
    internal class LogRegister {

        public string Username { get; set; }
        public DateTime Instant { get; set; }


        public override int GetHashCode() {
            return Username.GetHashCode();
        }
        public override bool Equals(object obj) {
            if (!(obj is LogRegister)) return false;

            LogRegister other = obj as LogRegister;
            return Username.Equals(other.Username);
        }
    }
}
