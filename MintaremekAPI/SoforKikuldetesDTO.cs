namespace MintaremekAPI
{
    public class SoforKikuldetesDTO
    {

        public int Id { get; set; }
        public string Nev { get; set; }
        public string Cel { get; set; }
        public DateTime Idopont { get; set; }

        public SoforKikuldetesDTO(int id, string Nev,  string cel, DateTime idopont) {
            this.Id = id;
            this.Nev = Nev;
            this.Cel = cel;
            this.Idopont = idopont;
        }

    }
}
