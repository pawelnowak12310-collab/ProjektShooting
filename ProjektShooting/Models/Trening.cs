using SQLite;
using System;

namespace ProjektShooting.Models
{
    public class Trening
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public DateTime Data { get; set; }
        public int CzasTrwania { get; set; }

        public int OddaneRzuty { get; set; }
        public int TrafioneRzuty { get; set; }
        public string TypTreningu { get; set; }

        [Ignore]
        public string Skutecznosc
        {
            get
            {
                if (OddaneRzuty == 0) return "0%";
                return $"{Math.Round((double)TrafioneRzuty / OddaneRzuty * 100, 1)}%";
            }
        }
    }
}