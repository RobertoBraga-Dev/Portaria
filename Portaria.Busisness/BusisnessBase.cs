using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects.DataClasses;

namespace Portaria.Busisness
{
    /// <summary>

    /// Classe Genérica de Negócio, contém as regras de CRUD.

    /// </summary>

    /// <typeparam name="T"></typeparam>

    public class BusinessBase<T> where T : EntityObject
    {

        /// <summary>

        /// Método da Business para Buscar Todos

        /// </summary>

        /// <returns></returns>

        public List<T> BuscarTodos()
        {

            return new AcessoDados<T>().GetAll().ToList();

        }



        /// <summary>

        /// Método responsável para buscar uma entidade

        /// </summary>

        /// <param name="id"></param>

        /// <returns></returns>

        public T Buscar(Guid id)
        {

            return new AcessoDados<T>().GetById(id);

        }



        /// <summary>

        /// Método para inserir uma entidade

        /// </summary>

        /// <param name="entidade"></param>

        public void Inserir(T entidade)
        {

            new AcessoDados<T>().Criar(entidade);

        }



        /// <summary>

        /// Método para editar uma entidade

        /// </summary>

        /// <param name="entidade"></param>

        public void Editar(T entidade)
        {

            new AcessoDados<T>().Atualizar(entidade);

        }



        /// <summary>

        /// Método para excluir uma entidade

        /// </summary>

        /// <param name="id"></param>

        public void Excluir(int id)
        {

            new AcessoDados<T>().Excluir(id);

        }

    }
}
