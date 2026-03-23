namespace ToDoList.DTO
{
    public class TareaRequestDTO
    {
        
        public string Titulo { get; set; } 
        public string Descripcion { get; set; }

        public bool Completada { get; set; }

        public TareaRequestDTO() { }


    }
}
