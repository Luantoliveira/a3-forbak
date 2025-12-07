using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto
{

    class FilmeRepository
    {
        public static List<Filme> filmes = new List<Filme>();
        private static long _id = 1;

        public static void addFilme(Filme filme)
        {
            filme.Id = _id;
            filmes.Add(filme);
            _id++;
        }

        public static void editar(long id, String nome, String data, String review, String personagens)
        {
            Filme filme = filmes.Find(x => x.Id == id);
            filme.Nome = nome;
            filme.Review = review;
            filme.Data = data;
            filme.Personagens = personagens;
        }

        public static List<Filme> listar()
        {
            return filmes.ToList();
        }

        public static void removeFilme(long id)
        {
            Filme filme = filmes.Find(x => x.Id == id);
            filmes.Remove(filme);
        }
    }
}
