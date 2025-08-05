using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArchiveProject.Entities {
    class Information : IComparable {

        public DateTime Date { get; set; }
        public double Spends { get; set; }
        public string Where { get; set; }
        public string What { get; set; }


        public Information() { }

        public Information(DateTime date, double spends, string where, string what) {
            Date = date;
            Spends = spends;
            Where = where;
            What = what;
        }

        public int CompareTo(object obj) {
            if(!(obj is Information)) {
                throw new ArgumentException("Comparing error: argument is not an information! ");
            }
            Information information = obj as Information;
            return Date.CompareTo(information.Date);
        }
    }
}
