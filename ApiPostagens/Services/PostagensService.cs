using ApiPostagens.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiPostagens.Services
{
    public class PostagensService
    {
        async private Task<string> GetPostagens()
        {
            List<Postagem> postagens = new List<Postagem>();
            HttpClient client = new HttpClient();

            string URI = "https://jsonplaceholder.typicode.com/posts";

            HttpResponseMessage responseMessage = await client.GetAsync(URI);

            if (responseMessage.IsSuccessStatusCode)
            {
                string post = await responseMessage.Content.ReadAsStringAsync();
                
                postagens = JsonConvert.DeserializeObject<List<Postagem>>();
            }

            return string.Empty;
        }
    }
}
