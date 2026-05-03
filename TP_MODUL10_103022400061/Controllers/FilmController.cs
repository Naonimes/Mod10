using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace TP_MODUL10_103022400061.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilmController : ControllerBase
    {
        
        private static List<Film> _listFilm = new List<Film>
        {
            new Film { Judul = "Inception", Sutradara = "Christopher Nolan", Tahun = "2010", Genre = "Sci-Fi", Rating = "9.0" },
            new Film { Judul = "Interstellar", Sutradara = "Christopher Nolan", Tahun = "2014", Genre = "Sci-Fi", Rating = "8.7" },
            new Film { Judul = "Parasite", Sutradara = "Bong Joon-ho", Tahun = "2019", Genre = "Thriller", Rating = "8.6" }
        };

        
        [HttpGet]
        public IEnumerable<Film> Get()
        {
            return _listFilm;
        }

        
        [HttpGet("{id}")]
        public Film Get(int id)
        {
            return _listFilm[id];
        }

        
        [HttpPost]
        public void Post([FromBody] Film filmBaru)
        {
            _listFilm.Add(filmBaru);
        }

        
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            _listFilm.RemoveAt(id);
        }
    }
}