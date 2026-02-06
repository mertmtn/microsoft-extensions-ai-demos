using CategorizeNews;
using Microsoft.Extensions.AI;
using OllamaSharp;

var categories = new List<string>
{
    "Spor",
    "Teknoloji",
    "Politika",
    "Ekonomi"
};

var newsList = new List<News>
{
    // Spor
    new News
    {
        Title = "Derbi Maçında Son Dakika Golü",
        Description = "Büyük çekişmeye sahne olan derbi, uzatma dakikalarında gelen golle sonuçlandı."
    },
    new News
    {
        Title = "Milli Takım Turnuvaya Galibiyetle Başladı",
        Description = "Milli takım, turnuvadaki ilk maçında etkili oyunuyla rakibini mağlup etti."
    },

    //Teknoloji
    new News
    {
        Title = "Yapay Zeka Günlük Hayata Entegre Oluyor",
        Description = "Yapay zeka tabanlı uygulamalar, eğitimden sağlığa birçok alanda aktif kullanılıyor."
    },

    // Politika
    new News
    {
        Title = "Mecliste Reform Paketi Gündemde",
        Description = "Ekonomi ve sosyal hakları kapsayan yeni reform paketi Meclis’te görüşülmeye başlandı."
    },
    new News
    {
        Title = "Dış Politika Zirvesinde İş Birliği Mesajı",
        Description = "Zirvede liderler, bölgesel güvenlik ve ticaret için ortak adımların önemini vurguladı."
    },
    new News
    {
        Title = "Yerel Yönetimlere Yeni Yetkiler",
        Description = "Yerel yönetimlerin karar alma süreçlerini güçlendirecek düzenleme açıklandı."
    },

    // Ekonomi
    new News
    {
        Title = "Enflasyon Verileri Açıklandı",
        Description = "Yeni enflasyon rakamları sonrası döviz ve borsa piyasalarında hareketlilik yaşandı."
    },
    new News
    {
        Title = "KOBİ’lere Yeni Finansman Desteği",
        Description = "Açıklanan paketle küçük ve orta ölçekli işletmelerin krediye erişimi kolaylaştırılacak."
    }
};

var endpoint = new Uri("http://localhost:11434/");
var modelName = "gemma3";
IChatClient client = new OllamaApiClient(endpoint, modelName);

var prompt = $@"var prompt = $@""There are some news headlines and descriptions. 
                Please match category for each news. 
                Output the category of each news in a bulleted list. 
                Format must like <title> - <category> for each news
                Example: First News - Technology
                News list \n {string.Join("\n", newsList.Select(n => $"- [{n.Title}: {n.Description}"))} \n
                Categories \n {string.Join("\n", categories.Select(c => $"- {c}"))}";

var getStreamingResponse = client.GetStreamingResponseAsync(prompt);
var chatResponse = await getStreamingResponse.ToChatResponseAsync();

Console.Write("Answer : ");

await foreach (var stream in getStreamingResponse)
{
    Console.Write(stream);
} 
