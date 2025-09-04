using AppBlazor.Entities;
namespace AppBlazor.Client.services
{
    public class LibroService
    {
        private List<LibroListCLS> lista;
        public LibroService() 
        {
        lista = new List<LibroListCLS>();
            lista.Add(new LibroListCLS { idlibro = 1, titulo = "libro 1" });
            lista.Add(new LibroListCLS { idlibro = 2, titulo = "libro 2" });
        }
        public List<LibroListCLS> listarLibros()
        {
            return lista;
        }
        public void eliminarLibro(int idlibro)
        {
            var listaQueda = lista.Where(p => p.idlibro != idlibro).ToList();
            lista = listaQueda;
        }
        public LibroFormCLS recuperarLibroPorId(int idlibro)
        {
            var obj = lista.Where(p => p.idlibro == idlibro).FirstOrDefault();
            if(obj != null)
            {
                return new LibroFormCLS { idLibro = obj.idlibro, titulo = obj.titulo, resumen="Resumen" };
            }
            else
            {
                return new LibroFormCLS();
            }
        }
        public void guardarLibro(LibroFormCLS oLibroFormCLS)
        {
            lista.Add(new LibroListCLS { idlibro = oLibroFormCLS.idLibro, titulo = oLibroFormCLS.titulo });
        }
    }
}
