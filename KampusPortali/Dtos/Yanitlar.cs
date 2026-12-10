namespace KampusPortali.Dtos
{
    // API hataları tek biçimde döner: genel mesaj + alan bazlı hatalar.
    public record HataYaniti(string Mesaj, Dictionary<string, string[]>? Hatalar = null)
    {
        public static HataYaniti Alan(string alan, string mesaj) =>
            new(mesaj, new Dictionary<string, string[]> { [alan] = new[] { mesaj } });
    }
}
