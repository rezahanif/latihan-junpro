using belajar.models;
using System;

namespace YourApp.Models
{
    public class Karyawan : Person
    {
        // ========== Encapsulation (private fields) ==========
        private string id;
        private string nama;
        private string idDep;
        private string idJabatan;

        // ========== Public Properties ==========
        public string Id_Karyawan
        {
            get => id;
            set => id = value;
        }

        public string Nama
        {
            get => nama;
            set => nama = value;
        }

        public string Id_Dep
        {
            get => idDep;
            set => idDep = value;
        }

        public string Id_Jabatan
        {
            get => idJabatan;
            set => idJabatan = value;
        }

        // ========== Polymorphism (override method) ==========
        public override string ShowInfo()
        {
            return $"{Id_Karyawan} - {Nama}";
        }
    }
}
