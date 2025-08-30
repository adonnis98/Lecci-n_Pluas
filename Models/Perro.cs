using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lección_Pluas.Models
{
    [Table ("Perros")]
    public class Perro
    {
        public Perro(string nombre, string raza, string color, int edad, DateTime fecha_nacimiento, decimal peso)
        {
            this.nombre = nombre;
            this.raza = raza;
            this.color = color;
            this.edad = edad;
            this.fecha_nacimiento = fecha_nacimiento;
            this.peso = peso;
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ID")]
        public int id { get; set; }

        [Required]
        [Column("NOMBRE")]
        [MaxLength(100)]
        public string nombre { get; set; }

        [Required]
        [Column("RAZA")]
        [MaxLength(100)]
        public string raza { get; set; }

        [Required]
        [Column("COLOR")]
        [MaxLength(100)]
        public  string color  { get; set; }

        [Required]
        [Column("EDAD")]
        [MaxLength(100)]
        public int edad { get; set;}

        [Required]
        [Column("FECHANACIMIENTO")]
        public DateTime fecha_nacimiento { get; set; }

        [Required]
        [Column("PESO")]
        [DataType("Decimaal(10,2)")]
        public decimal peso { get; set; }

        public void ImprimirInformacion()
        {
            Console.WriteLine($"ID: {id}");
            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Raza: {raza}");
            Console.WriteLine($"Color: {color}");
            Console.WriteLine($"Edad: {edad}");
            Console.WriteLine($"Fecha de Nacimiento: {fecha_nacimiento.ToShortDateString()}");
            Console.WriteLine($"Peso: {peso} kg");
        }

    }
}
