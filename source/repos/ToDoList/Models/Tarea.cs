namespace ToDoList.Models
{
    public class Tarea
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; } 
        public bool Completada { get; set; }
        public DateTime FechaCreacion { get; set; }

        public Tarea() { }

        public Tarea(int Id, string Titulo, string Descripcion, bool Completada, DateTime FechaCreacion)
        {
            this.Id= Id;
            this.Titulo = Titulo;
            this.Descripcion = Descripcion;
            this.Completada = Completada;
            this.FechaCreacion = FechaCreacion;
        }
    }
}
