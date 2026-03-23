using ToDoList.Models;
using ToDoList.Data;
using System.Collections.Generic;
using System.Linq;

namespace ToDoList.Services
{
    public class TareaService
    {
        private readonly AppDbContext context;

        public TareaService(AppDbContext context)
        {
            this.context = context;
        }

        public bool AgregarTarea(string Titulo, string Descripcion, bool Completada, DateTime FechaCreacion)
        {

            List<Tarea> LstTareas = context.Tareas.ToList();

            int i = 0;
            bool existe = false;

            while (i < LstTareas.Count && !existe)
            {

                Tarea t = LstTareas[i];

                if (t.Titulo.Equals(Titulo) && t.Descripcion.Equals(Descripcion))
                {
                    existe = true;
                }

                i++;

            }

            if (existe)
            {
                throw new Exception("La tarea ya existe");
            }

           
            Tarea tarea = new Tarea(0, Titulo, Descripcion, Completada, FechaCreacion);
            context.Tareas.Add(tarea);
            context.SaveChanges();

            return true;

        }

        public Tarea TraerTarea(int IdTarea)
        {
            List<Tarea> LstTareas = context.Tareas.ToList();

            int i = 0;
            Tarea encontrada = null;

            while (i < LstTareas.Count && encontrada == null)
            {
                Tarea t = LstTareas[i];

                if (t.Id == IdTarea)
                {

                    encontrada = t;

                }

                i++;
            }

            return encontrada;
        }

        public List<Tarea> TraerTareas()
        {
            List<Tarea> LstTareas = context.Tareas.ToList();
            List<Tarea> tareas = new List<Tarea>();

            foreach (Tarea t in LstTareas)
            {
                tareas.Add(t);
            }

            return tareas;
        }



        public bool EliminarTarea(int IdTarea)
        { 
            Tarea tareaEliminar = TraerTarea(IdTarea);

            if (tareaEliminar == null)
            {
                throw new Exception("La tarea no existe");
            }

            context.Tareas.Remove(tareaEliminar);
            context.SaveChanges();

            return true;

        }

        public bool ActualizarTarea(int IdTarea, string Titulo, string Descripcion, bool Completada, DateTime FechaCreacion)
        {
            Tarea tareaActualizar = TraerTarea(IdTarea);

            if (tareaActualizar == null)
            {
                throw new Exception("La tarea no existe");
            }

            tareaActualizar.Titulo = Titulo;
            tareaActualizar.Descripcion = Descripcion;
            tareaActualizar.Completada = Completada;

            context.Tareas.Update(tareaActualizar);
            context.SaveChanges();

            return true;


        }
    }
}