namespace KampusPortali.Dtos
{
    public record DersBilgisi(
        int Id,
        string Kod,
        string DersAdi,
        bool LabMi,
        string Grup,
        string Gun,
        string Baslangic,
        string Bitis,
        int? DerslikId,
        string? DerslikAdi,
        string? BinaAdi,
        int? AkademisyenId,
        string? AkademisyenAdi);

    public record DerslikBilgisi(int Id, string Ad, string? Blok, string? Kat, int? Kapasite, int? MekanId, string? BinaAdi);

    public record DerslikProgrami(DerslikBilgisi Derslik, List<DersBilgisi> Dersler);

    // BosKadar boşsa derslikte o gün başka ders yok demektir.
    public record BosDerslikBilgisi(DerslikBilgisi Derslik, string? BosKadar);

    public record BosDersliklerYaniti(string Gun, string Saat, List<BosDerslikBilgisi> Derslikler);
}
