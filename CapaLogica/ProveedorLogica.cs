using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos.EF;
using Entidades;

namespace CapaLogica
{
    public class ProveedorLogica
    {
        private Proveedor contexto;

        public ProveedorLogica()
        {
            contexto = new Proveedor();
        }

        public Cat_Provedores Insertar(Cat_Provedores entidad)
        {
            return contexto.Agregar(entidad);
        }

        public Cat_Provedores Modificar(Cat_Provedores entidad)
        {
            return contexto.Modificar(entidad);
        }

        public Cat_Provedores Eliminar(Cat_Provedores entidad)
        {
            contexto.Eliminar(entidad);
            return entidad;
        }

        public Cat_Provedores BuscarPorId(int id)
        {
            return contexto.BuscarUnico(x => x.Id_Proveedor.Equals(id));
        }

        public IEnumerable<Cat_Provedores> Listar()
        {
            return contexto.Listar();
        }
    }
}
