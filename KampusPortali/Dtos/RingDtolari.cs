namespace KampusPortali.Dtos
{
    public record RingDuragiBilgisi(int Id, string Ad, int Sira, int DakikaFarki, double Enlem, double Boylam);

    public record RingHattiBilgisi(int Id, string Ad, string Renk, string? Aciklama, bool AktifMi, List<RingDuragiBilgisi> Duraklar);

    public record RingDurakVarisi(int DurakId, string DurakAdi, string Saat);

    public record RingSeferBilgisi(int Id, string Kalkis, List<RingDurakVarisi> Varislar);

    public record RingSeferleriYaniti(int HatId, string HatAdi, string GunTuru, List<RingSeferBilgisi> Seferler);

    public record RingSiradakiSefer(int HatId, string HatAdi, string Renk, string? Saat, int? KalanDakika, string Durum);

    public record RingDurakSiradakiYaniti(int DurakId, string DurakAdi, string Tarih, string Saat, string GunTuru, List<RingSiradakiSefer> Hatlar);
}
