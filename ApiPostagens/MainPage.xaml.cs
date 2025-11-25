using ApiPostagens.Models;
using Newtonsoft.Json;
using System.Net.Http;

namespace ApiPostagens
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        async private void PostBtn_Clicked(object sender, EventArgs e)
        {
            Postagem user = new Postagem();
            HttpClient client = new HttpClient();

            string URI = "https://jsonplaceholder.typicode.com/posts";

            HttpResponseMessage responseMessage = await client.GetAsync(URI);
            

            if (responseMessage.IsSuccessStatusCode)
            {
                string postagem = await responseMessage.Content.ReadAsStringAsync();

                List<Postagem> usuarios = new List<Postagem>();
                usuarios = JsonConvert.DeserializeObject<List<Postagem>>(postagem);
            }
        }
    }

}
