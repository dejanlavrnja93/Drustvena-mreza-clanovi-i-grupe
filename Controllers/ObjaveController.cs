using DrustvenaMreza.Models;
using DrustvenaMreza.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;
namespace DrustvenaMreza.Controllers
{
    [ApiController]
    [Route("api/objave")]
    public class ObjaveController : ControllerBase
    {
        private PostDBRepository postDbRepository;

        public ObjaveController(PostDBRepository postDbRepository)
        {
            this.postDbRepository = postDbRepository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Objava>> GetAllPosts(int userID)
        {
            try
            {
                List<Objava> objave = postDbRepository.GetAllPosts();
                
                Object result = new
                {
                    Data = objave,
                    
                };
                return Ok(result);
            }
            catch (SqliteException ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Greška pri konekciji ili izvršavanju neispravnih SQL upita.");
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Greška u konverziji podataka.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Konekcija nije otvorena ili je otvorena više puta:");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Neočekivana greška.");
            }
        }
        [HttpPost]
        public ActionResult<Objava> Create([FromBody] Objava newPost)
        {
            try
            {
                if (newPost == null || string.IsNullOrWhiteSpace(newPost.Content))
                {
                    return BadRequest("Sadržaj objave je obavezan.");
                }

                
                Objava createdPost = postDbRepository.Create(newPost);

                return Ok(createdPost);
            }
            catch (SqliteException ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Greška pri konekciji ili izvršavanju neispravnih SQL upita.");
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Greška u konverziji podataka.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Konekcija nije otvorena ili je otvorena više puta:");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Neočekivana greška.");
            }


        }
    }

}




