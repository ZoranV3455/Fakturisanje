using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public abstract class Kupac
    {
        public int Id {  get; set; }
        public string Naziv { get; set; } = "";
        public string Adresa { get; set; } = "";
        public int OpstinaId {  get; set; }
        public Opstina Opstina { get; set; } = null!;

    }
}
